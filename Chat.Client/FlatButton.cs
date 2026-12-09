using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Chat.Client;

internal enum ButtonKind
{
    Primary,
    Ghost,
    Quiet
}

/// <summary>
/// Кнопка без системной рамки: заливка и состояния рисуются вручную.
/// </summary>
internal sealed class FlatButton : Button
{
    private bool hovered;
    private bool pressed;

    public FlatButton()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.Selectable,
            true);

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseDownBackColor = Color.Transparent;
        FlatAppearance.MouseOverBackColor = Color.Transparent;
        UseVisualStyleBackColor = false;
        Font = Theme.Button;
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ButtonKind Kind { get; set; } = ButtonKind.Primary;

    protected override void OnMouseEnter(EventArgs e)
    {
        hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        hovered = false;
        pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        pressed = true;
        Invalidate();
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        pressed = false;
        Invalidate();
        base.OnMouseUp(e);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        Invalidate();
        base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        Invalidate();
        base.OnLostFocus(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;
        Draw.Setup(graphics);
        graphics.Clear(Parent?.BackColor ?? Theme.Canvas);

        int radius = Kind == ButtonKind.Quiet ? 6 : Theme.RadiusControl;
        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);

        Color background = Color.Empty;
        Color border = Color.Empty;
        Color text;

        switch (Kind)
        {
            case ButtonKind.Primary:
                background = !Enabled ? Theme.SurfaceMuted
                    : pressed ? Theme.AccentPress
                    : hovered ? Theme.AccentHover
                    : Theme.Accent;
                text = Enabled ? Color.White : Theme.InkDisabled;
                break;

            case ButtonKind.Ghost:
                background = !Enabled ? Theme.SurfaceSubtle
                    : pressed ? Theme.AccentSoftHover
                    : hovered ? Theme.AccentSoft
                    : Theme.Surface;
                border = Enabled ? (hovered ? Theme.Accent : Theme.Line) : Theme.LineSoft;
                text = Enabled ? Theme.Ink : Theme.InkDisabled;
                break;

            default:
                if (hovered && Enabled)
                    background = pressed ? Theme.AccentSoftHover : Theme.AccentSoft;
                text = !Enabled ? Theme.InkDisabled : hovered ? Theme.Accent : Theme.InkMuted;
                break;
        }

        if (background.A > 0)
            Draw.FillRounded(graphics, bounds, radius, background);

        if (border.A > 0)
            Draw.StrokeRounded(graphics, bounds, radius, border);

        TextRenderer.DrawText(
            graphics,
            Text,
            Font,
            bounds,
            text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        if (Focused && Enabled)
        {
            var ring = bounds;
            ring.Inflate(-1, -1);
            using var pen = new Pen(Color.FromArgb(140, Theme.Accent), 2F);
            using GraphicsPath path = Draw.Rounded(ring, radius);
            graphics.DrawPath(pen, path);
        }
    }
}
