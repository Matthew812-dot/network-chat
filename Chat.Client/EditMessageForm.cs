using System.Drawing;
using Chat.Protocol;

namespace Chat.Client;

/// <summary>
/// Диалог правки сообщения в той же системе, что и основное окно.
/// </summary>
internal sealed class EditMessageForm : Form
{
    private readonly Label caption;
    private readonly FieldBox editor;
    private readonly Label errorLabel;
    private readonly Label hint;
    private readonly FlatButton save;
    private readonly FlatButton cancel;

    public EditMessageForm(string text)
    {
        Text = "Изменение сообщения";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(540, 320);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7F, 15F);
        BackColor = Theme.Canvas;

        caption = new Label
        {
            Name = "labelEditCaption",
            AutoSize = true,
            Font = Theme.SmallStrong,
            ForeColor = Theme.InkMuted,
            Text = "Текст сообщения"
        };

        editor = new FieldBox(multiline: true) { Name = "fieldEdit" };
        editor.Input.Name = "editInput";
        editor.Input.MaxLength = Wire.MaxTextLength;
        editor.Input.Text = text;

        errorLabel = new Label
        {
            Name = "labelEditError",
            AutoSize = true,
            Font = Theme.Small,
            ForeColor = Theme.Danger,
            Text = string.Empty
        };

        hint = new Label
        {
            Name = "labelEditHint",
            AutoSize = true,
            Font = Theme.Small,
            ForeColor = Theme.InkFaint,
            Text = "Shift+Enter переносит строку"
        };

        save = new FlatButton
        {
            Name = "btnSaveEdit",
            Text = "Сохранить",
            Kind = ButtonKind.Primary
        };

        cancel = new FlatButton
        {
            Name = "btnCancelEdit",
            Text = "Отмена",
            Kind = ButtonKind.Ghost,
            DialogResult = DialogResult.Cancel
        };

        save.Click += (_, _) =>
        {
            if (!ChatRules.IsValidText(editor.Input.Text))
            {
                errorLabel.Text = $"Введите текст длиной до {Wire.MaxTextLength} символов.";
                editor.Input.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
        };

        AcceptButton = save;
        CancelButton = cancel;

        Controls.Add(caption);
        Controls.Add(editor);
        Controls.Add(errorLabel);
        Controls.Add(hint);
        Controls.Add(save);
        Controls.Add(cancel);
    }

    public string MessageText => editor.Input.Text;

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);

        if (editor is null || errorLabel is null || caption is null || hint is null || save is null || cancel is null)
            return;

        const int pad = 20;
        const int buttonHeight = 38;
        int width = Math.Max(120, ClientSize.Width - pad * 2);
        int height = Math.Max(80, ClientSize.Height - 38 - 110);

        caption.Location = new Point(pad, 16);
        editor.SetBounds(pad, 38, width, height);
        errorLabel.Location = new Point(pad, 38 + height + 6);
        hint.Location = new Point(pad, 38 + height + 32);

        save.SetBounds(ClientSize.Width - pad - 132, ClientSize.Height - pad - buttonHeight, 132, buttonHeight);
        cancel.SetBounds(save.Left - 10 - 112, save.Top, 112, buttonHeight);
    }
}
