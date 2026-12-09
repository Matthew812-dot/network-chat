using System.Diagnostics.CodeAnalysis;
using System.Drawing;

namespace Chat.Client;

/// <summary>
/// Скруглённое поле ввода: рамка и фон рисуются, сам TextBox внутри без рамки.
/// </summary>
internal sealed class FieldBox : Panel
{
    private readonly bool multiline;
    private bool focused;

    public FieldBox(bool multiline = false)
    {
        this.multiline = multiline;

        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        BackColor = Theme.Canvas;
        Padding = new Padding(12, multiline ? 9 : 0, 12, multiline ? 9 : 0);

        Input = new TextBox
        {
            BorderStyle = BorderStyle.None,
            BackColor = Theme.SurfaceSubtle,
            ForeColor = Theme.Ink,
            Font = multiline ? Theme.Message : Theme.Body,
            Multiline = multiline,
            AcceptsReturn = multiline,
            ScrollBars = ScrollBars.None,
            TabStop = true
        };

        if (multiline)
            Input.Dock = DockStyle.Fill;

        Input.GotFocus += (_, _) =>
        {
            focused = true;
            Invalidate();
        };
        Input.LostFocus += (_, _) =>
        {
            focused = false;
            Invalidate();
        };
        Input.EnabledChanged += (_, _) => ApplyInputColors();

        Controls.Add(Input);
        ApplyInputColors();
    }

    public TextBox Input { get; }

    [AllowNull]
    public override string Text
    {
        get => Input.Text;
        set => Input.Text = value ?? string.Empty;
    }

    private void ApplyInputColors()
    {
        Input.BackColor = Input.Enabled ? Theme.SurfaceSubtle : Theme.SurfaceMuted;
        Input.ForeColor = Input.Enabled ? Theme.Ink : Theme.InkDisabled;
        Invalidate();
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);

        if (multiline)
            return;

        int width = Math.Max(0, ClientSize.Width - Padding.Horizontal);
        int height = Math.Min(Input.PreferredHeight, ClientSize.Height);
        Input.SetBounds(Padding.Left, (ClientSize.Height - height) / 2, width, height);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Input.Enabled = Enabled;
        ApplyInputColors();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Draw.Setup(e.Graphics);
        e.Graphics.Clear(Theme.Canvas);

        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        Color fill = Enabled ? Theme.SurfaceSubtle : Theme.SurfaceMuted;
        Color line = !Enabled ? Theme.LineSoft : focused ? Theme.Accent : Theme.Line;

        Draw.FillRounded(e.Graphics, bounds, Theme.RadiusControl, fill);
        Draw.StrokeRounded(e.Graphics, bounds, Theme.RadiusControl, line);
    }
}
