using System.Net.Sockets;
using Chat.Protocol;

namespace Chat.Server;

internal sealed class TcpChatServer(ChatRoom room, TcpListener listener)
{
    public async Task RunAsync(CancellationToken token)
    {
        listener.Start();
        Console.WriteLine($"Сервер слушает {listener.LocalEndpoint}. Для остановки нажмите Ctrl+C.");
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(token);
        var clients = new List<Task>();
        try
        {
            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync(lifetime.Token);
                clients.RemoveAll(task => task.IsCompletedSuccessfully);
                clients.Add(HandleClientAsync(client, lifetime.Token));
            }
        }
        catch (OperationCanceledException) when (lifetime.IsCancellationRequested)
        {
        }
        finally
        {
            listener.Stop();
            lifetime.Cancel();
            await Task.WhenAll(clients);
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken serverToken)
    {
        using (client)
        using (var lifetime = CancellationTokenSource.CreateLinkedTokenSource(serverToken))
        {
            var session = new ChatSession(lifetime);
            try
            {
                NetworkStream stream = client.GetStream();
                using var handshake = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
                handshake.CancelAfter(TimeSpan.FromSeconds(10));
                WireFrame? join = await Wire.ReadAsync(stream, handshake.Token);
                if (join is null)
                    return;

                ChatMessage[] history = [];
                string? error = join.Type == FrameType.Join
                    ? room.Join(session, join.Text, out history)
                    : "Сначала отправьте имя пользователя.";
                if (error is not null)
                {
                    await Wire.WriteAsync(stream, new(FrameType.Error, Text: error), handshake.Token);
                    return;
                }

                await Wire.WriteAsync(stream, new(FrameType.Welcome, Text: session.Name), handshake.Token);
                Task writer = WriteAsync(stream, session, history, lifetime.Token);
                Task reader = ReadAsync(stream, session, lifetime.Token);
                await Task.WhenAny(reader, writer);
                lifetime.Cancel();
                await Task.WhenAll(reader, writer);
            }
            catch (Exception exception) when (exception is IOException or SocketException or OperationCanceledException or InvalidDataException)
            {
                if (!lifetime.IsCancellationRequested && exception is not OperationCanceledException)
                    Console.Error.WriteLine($"Соединение закрыто: {exception.Message}");
            }
            finally
            {
                room.Leave(session);
            }
        }
    }

    private async Task ReadAsync(Stream stream, ChatSession session, CancellationToken token)
    {
        while (await Wire.ReadAsync(stream, token) is { } frame)
            room.Apply(session, frame);
    }

    private static async Task WriteAsync(
        Stream stream, ChatSession session, ChatMessage[] history, CancellationToken token)
    {
        foreach (ChatMessage message in history)
            await Wire.WriteAsync(stream, new(FrameType.Add, Message: message, FromHistory: true), token);

        await foreach (WireFrame frame in session.Outgoing.Reader.ReadAllAsync(token))
            await Wire.WriteAsync(stream, frame, token);
    }
}
