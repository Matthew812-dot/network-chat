using System.ComponentModel;
using System.Drawing;

namespace Chat.Client;

/// <summary>
/// Список участников: кружок с инициалами и ник. Свой ник выделен акцентом.
/// </summary>
internal sealed class UsersList : ListBox
{
    public UsersList()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        ItemHeight = 42;
        BorderStyle = BorderStyle.None;
        BackColor = Theme.Canvas;
        ForeColor = Theme.Ink;
        IntegralHeight = false;
        SelectionMode = SelectionMode.One;
        Font = Theme.Body;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Self { get; set; } = "";

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count)
            return;

        string name = Items[e.Index]?.ToString() ?? "";
        bool selected = (e.State & DrawItemState.Selected) != 0;
        bool self = Self.Length > 0 && string.Equals(name, Self, StringComparison.OrdinalIgnoreCase);

        var bounds = new Rectangle(0, e.Bounds.Y, ClientSize.Width, e.Bounds.Height);
        using (var background = new SolidBrush(Theme.Canvas))
            e.Graphics.FillRectangle(background, bounds);

        if (selected)
            Draw.FillRounded(e.Graphics, new Rectangle(2, bounds.Y + 2, bounds.Width - 4, bounds.Height - 4), Theme.RadiusControl, Theme.AccentSoft);

        var avatar = new Rectangle(6, bounds.Y + (bounds.Height - 26) / 2, 26, 26);
        Draw.DrawInitials(e.Graphics, avatar, name, Theme.InitialsSmall, Theme.AvatarColor(name));

        var textBounds = new Rectangle(avatar.Right + 10, bounds.Y, bounds.Width - avatar.Right - 14, bounds.Height);
        TextRenderer.DrawText(
            e.Graphics,
            name,
            Font,
            textBounds,
            self ? Theme.Accent : Theme.Ink,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }
}
