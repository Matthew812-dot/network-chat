using System.Buffers.Binary;
using System.Text.Json;

namespace Chat.Protocol;

public enum FrameType
{
    Join = 1, SendText, SendImage, Edit, Delete,
    Welcome, Error, Add, Edited, Deleted, Users, System
}

public sealed record WireFrame(
    FrameType Type, string? Text = null, Guid Id = default,
    ChatImage? Image = null, ChatMessage? Message = null,
    string[]? Users = null, DateTimeOffset Timestamp = default,
    bool CanModify = false, bool FromHistory = false);

public static class Wire
{
    public const int MaxImageBytes = 5 * 1024 * 1024;
    public const int MaxTextLength = 4000;
    private const int MaxFrameBytes = 8 * 1024 * 1024;

    public static async ValueTask<WireFrame?> ReadAsync(Stream stream, CancellationToken token)
    {
        var header = new byte[4];
        int read = await stream.ReadAsync(header, token).ConfigureAwait(false);
        if (read == 0)
            return null;

        await stream.ReadExactlyAsync(header.AsMemory(read), token).ConfigureAwait(false);
        int size = BinaryPrimitives.ReadInt32BigEndian(header);
        if (size <= 0 || size > MaxFrameBytes)
            throw new InvalidDataException("Недопустимый размер пакета.");

        var payload = new byte[size];
        await stream.ReadExactlyAsync(payload, token).ConfigureAwait(false);
        try
        {
            return JsonSerializer.Deserialize<WireFrame>(payload)
                ?? throw new InvalidDataException("Пустой пакет.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("Некорректный пакет.", exception);
        }
    }

    // Callers serialize writes to each connection.
    public static async ValueTask WriteAsync(Stream stream, WireFrame frame, CancellationToken token)
    {
        byte[] payload = JsonSerializer.SerializeToUtf8Bytes(frame);
        if (payload.Length > MaxFrameBytes)
            throw new InvalidDataException("Пакет слишком большой.");

        var header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, payload.Length);
        await stream.WriteAsync(header, token).ConfigureAwait(false);
        await stream.WriteAsync(payload, token).ConfigureAwait(false);
    }
}
