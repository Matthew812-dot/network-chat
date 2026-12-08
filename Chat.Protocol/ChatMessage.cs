namespace Chat.Protocol;

public sealed record ChatMessage(
    Guid Id, string Sender, DateTimeOffset SentAt, string? Text,
    ChatImage? Image = null, DateTimeOffset? EditedAt = null);

public sealed record ChatImage(string FileName, byte[] Content);
