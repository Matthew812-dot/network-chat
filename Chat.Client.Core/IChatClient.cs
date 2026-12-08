using Chat.Protocol;

namespace Chat.Client.Core;

public interface IChatClient : IAsyncDisposable
{
    // Notifications may arrive on a background thread. Handlers should return promptly.
    event Action<ChatEvent>? Received;

    Task ConnectAsync(string address, int port, string userName, CancellationToken cancellationToken = default);
    Task DisconnectAsync();
    Task SendAsync(string text, CancellationToken cancellationToken = default);
    Task EditAsync(Guid id, string text, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task SendImageAsync(ChatImage image, CancellationToken cancellationToken = default);
}

public abstract record ChatEvent;
public sealed record Connected(string UserName) : ChatEvent;
public sealed record Disconnected(string? Reason) : ChatEvent;
public sealed record MessageAdded(ChatMessage Message, bool CanModify, bool FromHistory) : ChatEvent;
public sealed record MessageEdited(ChatMessage Message) : ChatEvent;
public sealed record MessageDeleted(Guid Id) : ChatEvent;
public sealed record UsersChanged(IReadOnlyList<string> Users) : ChatEvent;
public sealed record SystemMessage(string Text, DateTimeOffset Timestamp) : ChatEvent;
public sealed record ChatError(string Text) : ChatEvent;
