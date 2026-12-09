using System.Drawing;
using System.Drawing.Drawing2D;

namespace Chat.Client;

/// <summary>
/// Отрисовка скруглений и инициалов — общая для всех контролов.
/// </summary>
internal static class Draw
{
    public static void Setup(Graphics graphics)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
    }

    public static GraphicsPath Rounded(Rectangle bounds, int radius)
    {
        int size = Math.Max(0, radius * 2);
        var path = new GraphicsPath();

        if (size <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        var arc = new Rectangle(bounds.Location, new Size(size, size));
        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - size;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - size;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void FillRounded(Graphics graphics, Rectangle bounds, int radius, Color color)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return;

        using GraphicsPath path = Rounded(bounds, radius);
        using var brush = new SolidBrush(color);
        graphics.FillPath(brush, path);
    }

    public static void StrokeRounded(Graphics graphics, Rectangle bounds, int radius, Color color)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return;

        using GraphicsPath path = Rounded(bounds, radius);
        using var pen = new Pen(color);
        graphics.DrawPath(pen, path);
    }

    public static void FillCircle(Graphics graphics, Rectangle bounds, Color color)
    {
        using var brush = new SolidBrush(color);
        graphics.FillEllipse(brush, bounds);
    }

    public static string Initials(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "?";

        string[] parts = name.Split([' ', '_', '-'], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return "?";

        string first = parts[0].Substring(0, 1);
        if (parts.Length == 1)
            return first.ToUpperInvariant();

        return (first + parts[^1].Substring(0, 1)).ToUpperInvariant();
    }

    public static void DrawInitials(Graphics graphics, Rectangle circle, string name, Font font, Color background)
    {
        FillCircle(graphics, circle, background);
        string initials = Initials(name);

        TextRenderer.DrawText(
            graphics,
            initials,
            font,
            circle,
            Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
