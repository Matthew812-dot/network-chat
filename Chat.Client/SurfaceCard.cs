using System.Drawing;

namespace Chat.Client;

/// <summary>
/// Белая скруглённая поверхность с тонкой рамкой: переписка и композер живут внутри.
/// </summary>
internal sealed class SurfaceCard : Panel
{
    public SurfaceCard()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        BackColor = Theme.Canvas;
        Padding = new Padding(12);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Draw.Setup(e.Graphics);
        e.Graphics.Clear(Theme.Canvas);

        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        Draw.FillRounded(e.Graphics, bounds, Theme.RadiusCard, Theme.Surface);
        Draw.StrokeRounded(e.Graphics, bounds, Theme.RadiusCard, Theme.LineSoft);
    }
}
