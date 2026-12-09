using System.Drawing;

namespace Chat.Client;

/// <summary>
/// Визуальная система чата. Все цвета, шрифты и радиусы живут здесь: контролы не задают цветов литералами.
/// Тёплая бумага вместо серого системного фона, чернила вместо чистого чёрного,
/// один акцент — глубокая сосна, янтарь только для упоминаний.
/// </summary>
internal static class Theme
{
    // Поверхности
    public static readonly Color Canvas = Color.FromArgb(0xF3, 0xF1, 0xEC);
    public static readonly Color Surface = Color.FromArgb(0xFF, 0xFF, 0xFF);
    public static readonly Color SurfaceSubtle = Color.FromArgb(0xF8, 0xF7, 0xF3);
    public static readonly Color SurfaceMuted = Color.FromArgb(0xF0, 0xEE, 0xE7);

    // Линии
    public static readonly Color Line = Color.FromArgb(0xDE, 0xDA, 0xD1);
    public static readonly Color LineSoft = Color.FromArgb(0xE9, 0xE6, 0xDF);

    // Текст
    public static readonly Color Ink = Color.FromArgb(0x1A, 0x1B, 0x1E);
    public static readonly Color InkMuted = Color.FromArgb(0x6E, 0x71, 0x76);
    public static readonly Color InkFaint = Color.FromArgb(0x9C, 0x9E, 0x9F);
    public static readonly Color InkDisabled = Color.FromArgb(0xB5, 0xB3, 0xAC);

    // Акцент
    public static readonly Color Accent = Color.FromArgb(0x14, 0x61, 0x4F);
    public static readonly Color AccentHover = Color.FromArgb(0x10, 0x52, 0x41);
    public static readonly Color AccentPress = Color.FromArgb(0x0C, 0x41, 0x33);
    public static readonly Color AccentSoft = Color.FromArgb(0xE6, 0xF0, 0xEC);
    public static readonly Color AccentSoftHover = Color.FromArgb(0xDA, 0xEA, 0xE3);

    // Сообщения
    public static readonly Color OwnCard = Color.FromArgb(0xE8, 0xF1, 0xEC);
    public static readonly Color OwnCardLine = Color.FromArgb(0xD3, 0xE4, 0xDA);
    public static readonly Color OtherCard = Color.FromArgb(0xFF, 0xFF, 0xFF);
    public static readonly Color OtherCardLine = Color.FromArgb(0xE6, 0xE2, 0xD9);

    // Упоминание
    public static readonly Color MentionCard = Color.FromArgb(0xFB, 0xF0, 0xC9);
    public static readonly Color MentionCardLine = Color.FromArgb(0xEC, 0xD9, 0x9C);
    public static readonly Color MentionText = Color.FromArgb(0x5E, 0x44, 0x00);
    public static readonly Color MentionBar = Color.FromArgb(0xD3, 0x9B, 0x1E);

    // Состояния
    public static readonly Color DotOk = Color.FromArgb(0x2E, 0x7D, 0x5B);
    public static readonly Color DotWarn = Color.FromArgb(0xB2, 0x7A, 0x1E);
    public static readonly Color DotBad = Color.FromArgb(0xB3, 0x26, 0x1E);
    public static readonly Color DotIdle = Color.FromArgb(0xA3, 0xA1, 0x9B);
    public static readonly Color Danger = Color.FromArgb(0xB3, 0x26, 0x1E);

    // Радиусы
    public const int RadiusCard = 14;
    public const int RadiusControl = 9;
    public const int RadiusChip = 13;

    private static readonly string TextFamily = Resolve("Segoe UI Variable Text", "Segoe UI");
    private static readonly string DisplayFamily = Resolve("Segoe UI Variable Display", "Segoe UI");

    public static readonly Font Title = new(DisplayFamily, 13.5F, FontStyle.Bold);
    public static readonly Font Body = new(TextFamily, 10F);
    public static readonly Font BodyStrong = new(TextFamily, 10F, FontStyle.Bold);
    public static readonly Font Message = new(TextFamily, 10.5F);
    public static readonly Font MessageStrong = new(TextFamily, 10.5F, FontStyle.Bold);
    public static readonly Font Name = new(TextFamily, 9.5F, FontStyle.Bold);
    public static readonly Font Small = new(TextFamily, 8.5F);
    public static readonly Font SmallStrong = new(TextFamily, 8.5F, FontStyle.Bold);
    public static readonly Font Button = new(TextFamily, 9.5F, FontStyle.Bold);
    public static readonly Font Initials = new(TextFamily, 9F, FontStyle.Bold);
    public static readonly Font InitialsSmall = new(TextFamily, 8F, FontStyle.Bold);

    // Пастель для аватаров: один и тот же ник всегда получает один и тот же цвет.
    private static readonly Color[] AvatarColors =
    [
        Color.FromArgb(0x3E, 0x6B, 0x8A),
        Color.FromArgb(0x8A, 0x5A, 0x3E),
        Color.FromArgb(0x4F, 0x7A, 0x46),
        Color.FromArgb(0x76, 0x4F, 0x72),
        Color.FromArgb(0x8A, 0x77, 0x3E),
        Color.FromArgb(0x4A, 0x6B, 0x6B)
    ];

    public static Color AvatarColor(string name)
    {
        if (string.IsNullOrEmpty(name))
            return AvatarColors[0];

        int hash = 17;
        foreach (char symbol in name)
            hash = unchecked(hash * 31 + symbol);

        return AvatarColors[(hash & 0x7FFFFFFF) % AvatarColors.Length];
    }

    private static string Resolve(string preferred, string fallback)
    {
        try
        {
            using var family = new FontFamily(preferred);
            return family.Name;
        }
        catch (ArgumentException)
        {
            return fallback;
        }
    }
}
