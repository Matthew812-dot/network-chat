using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Chat.Server;

Console.OutputEncoding = Encoding.UTF8;
int port = 5050;
if (args.Length > 2 || (args.Length > 0 && (!int.TryParse(args[0], out port) || port is < 1 or > 65535)))
{
    Console.Error.WriteLine("Использование: Chat.Server [порт от 1 до 65535] [путь к файлу истории]");
    return 1;
}

using var shutdown = new CancellationTokenSource();
ConsoleCancelEventHandler onCancel = (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    shutdown.Cancel();
};
Console.CancelKeyPress += onCancel;

try
{
    var store = new HistoryStore(args.Length == 2 ? args[1] : "chat-history.json");
    var room = new ChatRoom(store);
    var listener = new TcpListener(IPAddress.Any, port);
    await new TcpChatServer(room, listener).RunAsync(shutdown.Token);
    return 0;
}
catch (Exception exception) when (exception is IOException or SocketException or UnauthorizedAccessException or JsonException or InvalidDataException)
{
    Console.Error.WriteLine($"Ошибка сервера: {exception.Message}");
    return 1;
}
finally
{
    Console.CancelKeyPress -= onCancel;
}
