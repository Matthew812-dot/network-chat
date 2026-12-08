using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Chat.Protocol;

namespace Chat.Client.Core;

public sealed class TcpChatClient : IChatClient
{
    private readonly SemaphoreSlim lifecycle = new(1, 1);
    private Connection? current;
    private bool disposed;

    public event Action<ChatEvent>? Received;

    public async Task ConnectAsync(
        string address, int port, string userName, CancellationToken cancellationToken = default)
    {
        if (!IPAddress.TryParse(address, out IPAddress? ip))
            throw new ArgumentException("Введите IP-адрес сервера.", nameof(address));
        if (port is < 1 or > 65535)
            throw new ArgumentOutOfRangeException(nameof(port), "Порт должен быть от 1 до 65535.");
        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("Введите имя пользователя.", nameof(userName));

        await lifecycle.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (current is { } previous)
            {
                if (Volatile.Read(ref previous.Closed) == 0)
                    throw new InvalidOperationException("Клиент уже подключён.");
                await previous.ReceiveTask.ConfigureAwait(false);
            }

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(10));
            var socket = new TcpClient(ip.AddressFamily);
            try
            {
                await socket.ConnectAsync(ip, port, timeout.Token).ConfigureAwait(false);
                var connection = new Connection(socket);
                await Wire.WriteAsync(connection.Stream, new(FrameType.Join, Text: userName.Trim()), timeout.Token)
                    .ConfigureAwait(false);
                WireFrame? reply = await Wire.ReadAsync(connection.Stream, timeout.Token).ConfigureAwait(false);
                if (reply is { Type: FrameType.Error, Text: { } error })
                    throw new InvalidOperationException(error);
                if (reply is not { Type: FrameType.Welcome, Text: { } acceptedName })
                    throw new IOException("Сервер не подтвердил подключение.");

                Volatile.Write(ref current, connection);
                Publish(new Connected(acceptedName));
                connection.ReceiveTask = ReceiveAsync(connection);
            }
            catch (Exception exception)
            {
                socket.Dispose();
                if (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
                    throw new TimeoutException("Сервер не ответил вовремя.", exception);
                if (exception is SocketException or InvalidDataException)
                    throw new IOException("Не удалось подключиться к серверу чата.", exception);
                throw;
            }
        }
        finally
        {
            lifecycle.Release();
        }
    }

    public Task DisconnectAsync() => CloseAsync(disposing: false);

    public ValueTask DisposeAsync() => new(CloseAsync(disposing: true));

    private async Task CloseAsync(bool disposing)
    {
        await lifecycle.WaitAsync().ConfigureAwait(false);
        try
        {
            disposed |= disposing;
            if (current is { ReceiveTask.IsCompleted: false } connection)
            {
                Interlocked.Exchange(ref connection.LocalClose, 1);
                connection.Socket.Dispose();
                await connection.ReceiveTask.ConfigureAwait(false);
            }
            Volatile.Write(ref current, null);
        }
        finally
        {
            lifecycle.Release();
        }
    }

    public Task SendAsync(string text, CancellationToken cancellationToken = default) =>
        SendFrameAsync(new(FrameType.SendText, Text: CheckText(text)), cancellationToken);

    public Task EditAsync(Guid id, string text, CancellationToken cancellationToken = default) =>
        SendFrameAsync(new(FrameType.Edit, Text: CheckText(text), Id: id), cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        SendFrameAsync(new(FrameType.Delete, Id: id), cancellationToken);

    public Task SendImageAsync(ChatImage image, CancellationToken cancellationToken = default)
    {
        if (!ChatRules.IsValidImage(image))
            throw new ArgumentException("Выберите PNG или JPEG размером до 5 МБ.", nameof(image));
        return SendFrameAsync(new(FrameType.SendImage, Image: image), cancellationToken);
    }

    private static string CheckText(string text) => ChatRules.IsValidText(text)
        ? text.Trim()
        : throw new ArgumentException($"Введите текст длиной до {Wire.MaxTextLength} символов.", nameof(text));

    private async Task SendFrameAsync(WireFrame frame, CancellationToken token)
    {
        Connection connection = Volatile.Read(ref current)
            ?? throw new InvalidOperationException("Сначала подключитесь к серверу.");

        await connection.SendLock.WaitAsync(token).ConfigureAwait(false);
        try
        {
            token.ThrowIfCancellationRequested();
            if (Volatile.Read(ref connection.Closed) != 0 || Volatile.Read(ref connection.LocalClose) != 0)
                throw new InvalidOperationException("Соединение с сервером закрыто.");

            // Once a frame starts writing, finish it or close the connection.
            await Wire.WriteAsync(connection.Stream, frame, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is IOException or SocketException or ObjectDisposedException)
        {
            connection.Socket.Dispose();
            throw new IOException("Не удалось отправить данные. Соединение закрыто.", exception);
        }
        finally
        {
            connection.SendLock.Release();
        }
    }

    private async Task ReceiveAsync(Connection connection)
    {
        string reason = "Соединение с сервером потеряно.";
        try
        {
            while (await Wire.ReadAsync(connection.Stream, CancellationToken.None).ConfigureAwait(false) is { } frame)
            {
                ChatEvent? update = frame switch
                {
                    { Type: FrameType.Add, Message: { } message } =>
                        new MessageAdded(message, frame.CanModify, frame.FromHistory),
                    { Type: FrameType.Edited, Message: { } message } => new MessageEdited(message),
                    { Type: FrameType.Deleted } => new MessageDeleted(frame.Id),
                    { Type: FrameType.Users, Users: { } users } => new UsersChanged(users),
                    { Type: FrameType.System, Text: { } text } => new SystemMessage(text, frame.Timestamp),
                    { Type: FrameType.Error, Text: { } text } => new ChatError(text),
                    _ => null
                };

                if (update is not null)
                    Publish(update);
            }
        }
        catch (InvalidDataException)
        {
            reason = "Сервер прислал некорректные данные.";
        }
        catch (Exception exception) when (exception is IOException or SocketException or ObjectDisposedException)
        {
        }
        finally
        {
            connection.Socket.Dispose();
            Volatile.Write(ref connection.Closed, 1);
            Publish(new Disconnected(Volatile.Read(ref connection.LocalClose) == 1 ? null : reason));
        }
    }

    private void Publish(ChatEvent update)
    {
        if (Received is not { } subscribers)
            return;

        foreach (Action<ChatEvent> subscriber in subscribers.GetInvocationList().Cast<Action<ChatEvent>>())
        {
            try
            {
                subscriber(update);
            }
            catch (Exception exception)
            {
                Trace.TraceError(exception.ToString());
            }
        }
    }

    private sealed class Connection(TcpClient socket)
    {
        public TcpClient Socket { get; } = socket;
        public NetworkStream Stream { get; } = socket.GetStream();
        public SemaphoreSlim SendLock { get; } = new(1, 1);
        public Task ReceiveTask { get; set; } = Task.CompletedTask;
        public int LocalClose;
        public int Closed;
    }
}
