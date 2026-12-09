using System.Drawing;
using Chat.Protocol;

namespace Chat.Client;

/// <summary>
/// Сообщение переписки: слева аватар и карточка у собеседников, справа карточка у своих.
/// Карточка, аватар и подсветка упоминания рисуются вручную, текст и картинка — дочерние контролы.
/// </summary>
internal sealed class MessageView : UserControl
{
    private const int AvatarSize = 32;
    private const int AvatarGap = 10;
    private const int Inset = 12;
    private const int MetaHeight = 18;
    private const int MentionBarWidth = 3;

    private readonly Label author;
    private readonly Label meta;
    private readonly Label body;
    private readonly PictureBox preview;
    private readonly FlowLayoutPanel actions;
    private readonly Button editButton;
    private readonly Button deleteButton;
    private readonly Button saveButton;

    private ChatMessage? message;
    private bool own;
    private bool canModify;
    private bool mentioned;
    private Image? thumbnail;
    private Rectangle cardRect;
    private Color cardColor = Theme.OtherCard;
    private bool laying;

    public MessageView(Guid id, Action<Guid> edit, Action<Guid> delete, Action<Guid> save)
    {
        SuspendLayout();

        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        AutoScaleMode = AutoScaleMode.None;
        BackColor = Theme.Surface;
        Margin = new Padding(0, 0, 0, 4);
        Padding = new Padding(4, 4, 4, 4);

        author = new Label
        {
            Name = "messageHeader",
            AutoSize = false,
            AutoEllipsis = true,
            Font = Theme.Name,
            ForeColor = Theme.Ink,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };
        meta = new Label
        {
            Name = "messageTime",
            AutoSize = false,
            Font = Theme.Small,
            ForeColor = Theme.InkFaint,
            TextAlign = ContentAlignment.MiddleRight,
            UseMnemonic = false
        };
        body = new Label
        {
            Name = "messageText",
            AutoSize = false,
            Font = Theme.Message,
            ForeColor = Theme.Ink,
            UseMnemonic = false
        };
        preview = new PictureBox
        {
            Name = "messageImage",
            SizeMode = PictureBoxSizeMode.Zoom,
            Visible = false,
            TabStop = false
        };

        editButton = CreateAction("Изменить");
        deleteButton = CreateAction("Удалить");
        saveButton = CreateAction("Сохранить");
        editButton.Click += (_, _) => edit(id);
        deleteButton.Click += (_, _) => delete(id);
        saveButton.Click += (_, _) => save(id);

        actions = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0),
            Padding = new Padding(0),
            BackColor = Theme.OtherCard
        };
        actions.Controls.Add(editButton);
        actions.Controls.Add(saveButton);
        actions.Controls.Add(deleteButton);

        Controls.Add(preview);
        Controls.Add(body);
        Controls.Add(meta);
        Controls.Add(author);
        Controls.Add(actions);

        ResumeLayout(false);
    }

    public ChatMessage? Message => message;

    public bool CanModify => canModify;

    public void ShowMessage(ChatMessage message, bool canModify, bool mentioned, bool own)
    {
        this.message = message;
        this.canModify = canModify;
        this.mentioned = mentioned;
        this.own = own;

        cardColor = mentioned ? Theme.MentionCard : own ? Theme.OwnCard : Theme.OtherCard;

        author.Text = message.Sender;
        author.ForeColor = mentioned ? Theme.MentionText : Theme.Ink;

        string time = message.SentAt.ToLocalTime().ToString("HH:mm");
        if (message.EditedAt is { } editedAt)
            time += $"  (изменено {editedAt.ToLocalTime():HH:mm})";
        meta.Text = time;
        meta.ForeColor = mentioned ? Color.FromArgb(0x8A, 0x6E, 0x2A) : Theme.InkFaint;

        bool hasText = !string.IsNullOrWhiteSpace(message.Text);
        body.Visible = hasText;
        body.Text = message.Text ?? string.Empty;
        body.ForeColor = mentioned ? Theme.MentionText : Theme.Ink;

        if (message.Image is null)
            ClearThumbnail();

        editButton.Visible = canModify && hasText;
        deleteButton.Visible = canModify;
        saveButton.Visible = message.Image is not null;

        ApplySurfaceColors();
        LayoutContent();
        Invalidate();
    }

    public void SetThumbnail(Image image)
    {
        ClearThumbnail();
        thumbnail = image;
        preview.Image = image;
        preview.Visible = true;
        LayoutContent();
        Invalidate();
    }

    public void ShowImageError()
    {
        ClearThumbnail();
        body.Visible = true;
        body.ForeColor = Theme.Danger;
        body.Text = "Не удалось отобразить изображение.";
        ApplySurfaceColors();
        LayoutContent();
        Invalidate();
    }

    private void ClearThumbnail()
    {
        preview.Image = null;
        preview.Visible = false;
        thumbnail?.Dispose();
        thumbnail = null;
    }

    private void ApplySurfaceColors()
    {
        author.BackColor = cardColor;
        meta.BackColor = cardColor;
        body.BackColor = cardColor;
        preview.BackColor = cardColor;
        actions.BackColor = cardColor;
        BackColor = Theme.Surface;
    }

    private static Button CreateAction(string text)
    {
        var button = new FlatButton
        {
            Name = "action" + text,
            Text = text,
            Kind = ButtonKind.Quiet,
            Font = Theme.Small,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(6, 2, 6, 2),
            Margin = new Padding(0, 0, 4, 0),
            TabStop = false
        };
        return button;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (cardRect.Width <= 0 || cardRect.Height <= 0)
            return;

        Draw.Setup(e.Graphics);

        Color line = mentioned ? Theme.MentionCardLine : own ? Theme.OwnCardLine : Theme.OtherCardLine;
        Draw.FillRounded(e.Graphics, cardRect, Theme.RadiusCard, cardColor);
        Draw.StrokeRounded(e.Graphics, cardRect, Theme.RadiusCard, line);

        if (mentioned)
        {
            var bar = new Rectangle(cardRect.X + 1, cardRect.Y + 10, MentionBarWidth, cardRect.Height - 20);
            Draw.FillRounded(e.Graphics, bar, 2, Theme.MentionBar);
        }

        if (!own)
        {
            var avatar = new Rectangle(Padding.Left, cardRect.Y, AvatarSize, AvatarSize);
            Draw.DrawInitials(e.Graphics, avatar, author.Text, Theme.Initials, Theme.AvatarColor(author.Text));
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutContent();
    }

    private void LayoutContent()
    {
        if (laying || IsDisposed || body is null || author is null || meta is null || preview is null || actions is null)
            return;

        laying = true;
        try
        {
            int rowWidth = Math.Max(160, ClientSize.Width - Padding.Horizontal);
            int maxCard = Math.Max(200, (int)(rowWidth * 0.76));
            int contentLeft = mentioned ? Inset + MentionBarWidth + 2 : Inset;

            Size metaSize = TextRenderer.MeasureText(meta.Text, meta.Font);
            int metaWidth = Math.Min(metaSize.Width + 2, maxCard / 2);
            int innerWidth = Math.Max(80, maxCard - contentLeft - Inset);

            bool hasText = body.Visible && !string.IsNullOrEmpty(body.Text);
            Size textSize = hasText
                ? TextRenderer.MeasureText(
                    body.Text,
                    body.Font,
                    new Size(innerWidth, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl)
                : Size.Empty;

            int imageWidth = preview.Visible && thumbnail is not null ? thumbnail.Width : 0;
            int imageHeight = preview.Visible && thumbnail is not null ? thumbnail.Height : 0;

            int contentWidth = Math.Max(textSize.Width, imageWidth);
            int cardWidth = Math.Min(maxCard, Math.Max(contentWidth, 132) + contentLeft + Inset);

            int actionsHeight = 0;
            int actionsWidth = 0;
            if (editButton.Visible || deleteButton.Visible || saveButton.Visible)
            {
                Size actionSize = actions.GetPreferredSize(Size.Empty);
                actionsWidth = actionSize.Width;
                actionsHeight = actionSize.Height;

                // Карточка обязана вместить строку действий, иначе кнопки вылезают за скругление.
                cardWidth = Math.Min(maxCard, Math.Max(cardWidth, actionsWidth + contentLeft + Inset));
            }

            innerWidth = Math.Max(80, cardWidth - contentLeft - Inset);

            int height = Inset + MetaHeight;
            if (hasText)
                height += 2 + textSize.Height;
            if (imageHeight > 0)
                height += 8 + imageHeight;
            if (actionsHeight > 0)
                height += 4 + actionsHeight;
            height += Inset;

            int cardX = own
                ? Padding.Left + rowWidth - cardWidth
                : Padding.Left + AvatarSize + AvatarGap;
            cardRect = new Rectangle(cardX, Padding.Top, cardWidth, height);

            author.SetBounds(cardRect.X + contentLeft, cardRect.Y + Inset - 1, Math.Max(40, innerWidth - metaWidth), MetaHeight);
            meta.SetBounds(cardRect.Right - Inset - metaWidth, cardRect.Y + Inset - 1, metaWidth, MetaHeight);

            int y = cardRect.Y + Inset + MetaHeight + 2;
            if (hasText)
            {
                body.SetBounds(cardRect.X + contentLeft, y, innerWidth, textSize.Height + 2);
                y += textSize.Height + 2;
            }

            if (imageHeight > 0)
            {
                int width = Math.Min(imageWidth, innerWidth);
                preview.SetBounds(cardRect.X + contentLeft, y + 8, width, imageHeight);
                y += 8 + imageHeight;
            }

            if (actionsHeight > 0)
                actions.SetBounds(cardRect.Right - Inset - actionsWidth, cardRect.Bottom - Inset - actionsHeight, actionsWidth, actionsHeight);

            Height = cardRect.Bottom + Padding.Bottom;
        }
        finally
        {
            laying = false;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            preview.Image = null;
            thumbnail?.Dispose();
            thumbnail = null;
        }

        base.Dispose(disposing);
    }
}
