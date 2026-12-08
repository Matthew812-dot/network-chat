namespace Chat.Protocol;

public static class ChatRules
{
    public static bool IsValidText(string? text) =>
        !string.IsNullOrWhiteSpace(text) && text.Length <= Wire.MaxTextLength;

    public static bool IsValidImage(ChatImage? image)
    {
        if (image?.Content is not { Length: > 0 and <= Wire.MaxImageBytes } content ||
            string.IsNullOrWhiteSpace(image.FileName) || image.FileName.Length > 120 ||
            image.FileName.Any(char.IsControl) ||
            image.FileName.IndexOfAny(['/', '\\', ':', '*', '?', '"', '<', '>', '|']) >= 0)
            return false;

        ReadOnlySpan<byte> bytes = content;
        return Path.GetExtension(image.FileName).ToLowerInvariant() switch
        {
            ".png" => bytes.StartsWith((ReadOnlySpan<byte>)[137, 80, 78, 71, 13, 10, 26, 10]),
            ".jpg" or ".jpeg" => bytes.StartsWith((ReadOnlySpan<byte>)[255, 216, 255]),
            _ => false
        };
    }
}
