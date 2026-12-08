using System.Drawing;
using Chat.Protocol;

namespace Chat.Client;

/// <summary>
/// Одно сообщение переписки: заголовок, текст и необязательная миниатюра.
/// Кнопки правки и удаления показываются только для сообщений, которые сервер разрешил менять.
/// </summary>
internal sealed class MessageView : UserControl
{
    private const int RowHeight = 24;

    private static readonly Font ActionFont = new("Segoe UI", 8.25F);
    private static readonly Color OwnBackground = Color.FromArgb(232, 242, 255);
    private static readonly Color OtherBackground = Color.FromArgb(248, 248, 248);
    private static readonly Color MentionBackground = Color.FromArgb(255, 236, 170);
    private static readonly Color TextColor = Color.FromArgb(25, 25, 25);
    private static readonly Color ErrorColor = Color.Firebrick;

    private readonly Label header;
    private readonly Label body;
    private readonly PictureBox preview;
    private readonly FlowLayoutPanel actions;
    private readonly Button editButton;
    private readonly Button deleteButton;
    private readonly Button saveButton;
    private readonly Font headerFont;
    private readonly Font bodyFont;
    private readonly Font mentionFont;

    private Image? thumbnail;
    private bool suppressingLayout;

    public MessageView(Guid id, Action<Guid> edit, Action<Guid> delete, Action<Guid> save)
    {
        SuspendLayout();

        AutoScaleMode = AutoScaleMode.None;
        Margin = new Padding(0, 0, 0, 8);
        Padding = new Padding(10, 6, 10, 8);
        BackColor = OtherBackground;
        BorderStyle = BorderStyle.FixedSingle;

        headerFont = new Font(Font.FontFamily, 8.25F, FontStyle.Bold);
        bodyFont = new Font(Font.FontFamily, 10F);
        mentionFont = new Font(Font.FontFamily, 10F, FontStyle.Bold);

        header = new Label
        {
            Name = "messageHeader",
            AutoSize = true,
            Font = headerFont,
            ForeColor = Color.FromArgb(95, 95, 95),
            UseMnemonic = false
        };
        body = new Label
        {
            Name = "messageText",
            AutoSize = false,
            Font = bodyFont,
            ForeColor = TextColor,
            UseMnemonic = false
        };
        preview = new PictureBox
        {
            Name = "messageImage",
            SizeMode = PictureBoxSizeMode.Zoom,
            Visible = false,
            BackColor = Color.FromArgb(235, 235, 235),
            BorderStyle = BorderStyle.FixedSingle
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
            Padding = new Padding(0)
        };
        actions.Controls.Add(editButton);
        actions.Controls.Add(saveButton);
        actions.Controls.Add(deleteButton);

        Controls.Add(preview);
        Controls.Add(body);
        Controls.Add(header);
        Controls.Add(actions);

        MinimumSize = new Size(160, 40);
        ResumeLayout(false);
    }

    public ChatMessage? Message { get; private set; }

    public bool CanModify { get; private set; }

    public void ShowMessage(ChatMessage message, bool canModify, bool mentioned, bool own)
    {
        Message = message;
        CanModify = canModify;

        string headerText = $"{message.Sender} · {message.SentAt.ToLocalTime():dd.MM.yyyy HH:mm}";
        if (message.EditedAt is { } editedAt)
            headerText += $" · изменено {editedAt.ToLocalTime():HH:mm}";
        header.Text = headerText;

        BackColor = own ? OwnBackground : OtherBackground;

        bool hasText = !string.IsNullOrWhiteSpace(message.Text);
        body.Visible = hasText;
        body.Text = message.Text ?? string.Empty;
        body.ForeColor = TextColor;
        body.Font = mentioned ? mentionFont : bodyFont;
        body.BackColor = mentioned ? MentionBackground : Color.Transparent;

        if (message.Image is null)
            ClearThumbnail();

        editButton.Visible = canModify && hasText;
        deleteButton.Visible = canModify;
        saveButton.Visible = message.Image is not null;
        LayoutContent();
    }

    public void SetThumbnail(Image image)
    {
        ClearThumbnail();
        thumbnail = image;
        preview.Image = image;
        preview.Visible = true;
        LayoutContent();
    }

    public void ShowImageError()
    {
        ClearThumbnail();
        body.Visible = true;
        body.Font = bodyFont;
        body.BackColor = Color.Transparent;
        body.ForeColor = ErrorColor;
        body.Text = "Не удалось отобразить изображение.";
        LayoutContent();
    }

    private void ClearThumbnail()
    {
        preview.Image = null;
        preview.Visible = false;
        thumbnail?.Dispose();
        thumbnail = null;
    }

    private static Button CreateAction(string text)
    {
        var button = new Button
        {
            Name = "action" + text,
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlatStyle = FlatStyle.Flat,
            Font = ActionFont,
            ForeColor = Color.FromArgb(0, 90, 158),
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(0),
            TabStop = false
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutContent();
    }

    private void LayoutContent()
    {
        // OnResize приходит и во время конструктора, когда дочерних контролов ещё нет.
        if (suppressingLayout || IsDisposed || actions is null || header is null || body is null || preview is null)
            return;

        suppressingLayout = true;
        try
        {
            int width = Math.Max(120, ClientSize.Width - Padding.Horizontal);
            int y = Padding.Top;

            Size actionSize = actions.GetPreferredSize(Size.Empty);
            int actionsWidth = Math.Min(actionSize.Width, Math.Max(0, width / 2));
            actions.SetBounds(Padding.Left + width - actionsWidth, y, actionsWidth, RowHeight);

            header.MaximumSize = new Size(Math.Max(80, width - actionsWidth - 10), 0);
            header.Location = new Point(Padding.Left, y + 2);
            int headerHeight = Math.Max(RowHeight, header.PreferredSize.Height);
            y += headerHeight + 2;

            if (body.Visible)
            {
                Size textSize = TextRenderer.MeasureText(
                    body.Text,
                    body.Font,
                    new Size(width, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                int textHeight = Math.Max(textSize.Height, body.Font.Height) + 6;
                body.SetBounds(Padding.Left, y, width, textHeight);
                y += textHeight + 2;
            }

            if (preview.Visible && thumbnail is not null)
            {
                preview.SetBounds(Padding.Left, y, Math.Min(thumbnail.Width, width), thumbnail.Height);
                y += thumbnail.Height + 4;
            }

            Height = y + Padding.Bottom;
        }
        finally
        {
            suppressingLayout = false;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            preview.Image = null;
            thumbnail?.Dispose();
            thumbnail = null;
            headerFont.Dispose();
            bodyFont.Dispose();
            mentionFont.Dispose();
        }

        base.Dispose(disposing);
    }
}
