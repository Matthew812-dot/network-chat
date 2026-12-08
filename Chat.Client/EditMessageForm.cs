using System.Drawing;
using Chat.Protocol;

namespace Chat.Client;

/// <summary>
/// Небольшой диалог для правки текста сообщения. Проверка длины — та же, что у сервера.
/// </summary>
internal sealed class EditMessageForm : Form
{
    private readonly TextBox input;

    public EditMessageForm(string text)
    {
        Text = "Изменение сообщения";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(480, 240);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7F, 15F);

        input = new TextBox
        {
            Name = "editInput",
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            MaxLength = Wire.MaxTextLength,
            Text = text,
            Font = new Font("Segoe UI", 10F)
        };

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 12, 12, 0)
        };
        body.Controls.Add(input);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 48,
            Padding = new Padding(0, 8, 0, 0)
        };

        var save = new Button { Name = "btnSaveEdit", Text = "Сохранить", Size = new Size(110, 30) };
        var cancel = new Button
        {
            Name = "btnCancelEdit",
            Text = "Отмена",
            Size = new Size(90, 30),
            DialogResult = DialogResult.Cancel
        };
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);

        save.Click += (_, _) =>
        {
            if (!ChatRules.IsValidText(input.Text))
            {
                MessageBox.Show(
                    this,
                    $"Введите текст длиной до {Wire.MaxTextLength} символов.",
                    "Проверка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
        };

        AcceptButton = save;
        CancelButton = cancel;

        Controls.Add(body);
        Controls.Add(buttons);
    }

    public string MessageText => input.Text;
}
