using System.ComponentModel;
using System.Drawing;

namespace Chat.Client;

internal enum StatusKind
{
    Idle,
    Ok,
    Warn,
    Bad
}

/// <summary>
/// Пилюля статуса в шапке: точка состояния и текст. Наследуется от Label,
/// чтобы текст оставался доступен средствам автоматизации.
/// </summary>
internal sealed class StatusChip : Label
{
    private StatusKind kind = StatusKind.Idle;

    public StatusChip()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        AutoSize = false;
        Font = Theme.Small;
        BackColor = Theme.Canvas;
        ForeColor = Theme.InkMuted;
        Height = 28;
        Width = 140;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public StatusKind Kind
    {
        get => kind;
        set
        {
            if (kind == value)
                return;

            kind = value;
            Invalidate();
        }
    }

    public void SetStatus(string text, StatusKind value)
    {
        Text = text;
        Kind = value;
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);

        int width = TextRenderer.MeasureText(Text, Font).Width + 42;
        Width = Math.Max(96, width);
        Invalidate();
    }

    private Color DotColor() => kind switch
    {
        StatusKind.Ok => Theme.DotOk,
        StatusKind.Warn => Theme.DotWarn,
        StatusKind.Bad => Theme.DotBad,
        _ => Theme.DotIdle
    };

    protected override void OnPaint(PaintEventArgs e)
    {
        Draw.Setup(e.Graphics);
        e.Graphics.Clear(Theme.Canvas);

        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        Draw.FillRounded(e.Graphics, bounds, bounds.Height / 2, Theme.Surface);
        Draw.StrokeRounded(e.Graphics, bounds, bounds.Height / 2, Theme.Line);

        var dot = new Rectangle(13, (Height - 8) / 2, 8, 8);
        Draw.FillCircle(e.Graphics, dot, DotColor());

        var textBounds = new Rectangle(29, 0, Width - 29 - 13, Height);
        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            textBounds,
            kind == StatusKind.Bad ? Theme.Danger : Theme.InkMuted,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
