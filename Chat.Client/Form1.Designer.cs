namespace Chat.Client;

partial class Form1
{
    private readonly System.ComponentModel.IContainer components = new System.ComponentModel.Container();

    private readonly Panel topPanel = new();
    private readonly Label labelTitle = new();
    private readonly StatusChip chipStatus = new();
    private readonly Panel topDivider = new();
    private readonly Label labelIp = new();
    private readonly Label labelPort = new();
    private readonly Label labelNick = new();
    private readonly FieldBox fieldIp = new();
    private readonly FieldBox fieldPort = new();
    private readonly FieldBox fieldNick = new();
    private readonly FlatButton btnConnect = new();
    private readonly FlatButton btnDisconnect = new();

    private readonly TableLayoutPanel shell = new();
    private readonly SurfaceCard cardTranscript = new();
    private readonly Panel conversationPanel = new();
    private readonly FlowLayoutPanel flowMessages = new();
    private readonly Label emptyState = new();
    private readonly Panel composerDivider = new();
    private readonly Panel composerPanel = new();
    private readonly FieldBox fieldInput = new(multiline: true);
    private readonly FlatButton btnSend = new();
    private readonly FlatButton btnAttach = new();
    private readonly Label labelHint = new();

    private readonly Panel railPanel = new();
    private readonly Label labelUsers = new();
    private readonly Label labelUsersCount = new();
    private readonly Panel usersDivider = new();
    private readonly UsersList listUsers = new();

    private TextBox textBoxIp = null!;
    private TextBox textBoxPort = null!;
    private TextBox textBoxNick = null!;
    private TextBox textBoxInput = null!;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components.Dispose();

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        SuspendLayout();

        ClientSize = new Size(1080, 720);
        MinimumSize = new Size(980, 640);
        Text = "Сетевой чат";
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Canvas;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;

        // ── Шапка: название, статус и строка подключения ─────────────────────────
        topPanel.Dock = DockStyle.Top;
        topPanel.Size = new Size(1080, 116);
        topPanel.BackColor = Theme.Canvas;

        labelTitle.AutoSize = true;
        labelTitle.Name = "labelTitle";
        labelTitle.Text = "Сетевой чат";
        labelTitle.Font = Theme.Title;
        labelTitle.ForeColor = Theme.Ink;
        labelTitle.Location = new Point(24, 16);

        chipStatus.Name = "labelStatus";
        chipStatus.Text = "Не подключено";
        chipStatus.SetBounds(1080 - 24 - 150, 14, 150, 28);
        chipStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        topDivider.Dock = DockStyle.Bottom;
        topDivider.Height = 1;
        topDivider.BackColor = Theme.LineSoft;

        labelIp.AutoSize = true;
        labelIp.Name = "labelIp";
        labelIp.Text = "IPv4";
        labelIp.Font = Theme.Small;
        labelIp.ForeColor = Theme.InkMuted;
        labelIp.Location = new Point(24, 60);

        fieldIp.Name = "fieldIp";
        fieldIp.SetBounds(24, 78, 136, 34);
        textBoxIp = fieldIp.Input;
        textBoxIp.Name = "textBoxIp";
        textBoxIp.Text = "127.0.0.1";

        labelPort.AutoSize = true;
        labelPort.Name = "labelPort";
        labelPort.Text = "Порт";
        labelPort.Font = Theme.Small;
        labelPort.ForeColor = Theme.InkMuted;
        labelPort.Location = new Point(172, 60);

        fieldPort.Name = "fieldPort";
        fieldPort.SetBounds(172, 78, 82, 34);
        textBoxPort = fieldPort.Input;
        textBoxPort.Name = "textBoxPort";
        textBoxPort.Text = "5050";

        labelNick.AutoSize = true;
        labelNick.Name = "labelNick";
        labelNick.Text = "Ник";
        labelNick.Font = Theme.Small;
        labelNick.ForeColor = Theme.InkMuted;
        labelNick.Location = new Point(266, 60);

        fieldNick.Name = "fieldNick";
        fieldNick.SetBounds(266, 78, 166, 34);
        textBoxNick = fieldNick.Input;
        textBoxNick.Name = "textBoxNick";
        textBoxNick.MaxLength = 32;
        textBoxNick.PlaceholderText = "Ваш ник";

        btnConnect.Name = "btnConnect";
        btnConnect.Text = "Подключиться";
        btnConnect.Kind = ButtonKind.Primary;
        btnConnect.SetBounds(450, 78, 140, 34);

        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Text = "Отключиться";
        btnDisconnect.Kind = ButtonKind.Ghost;
        btnDisconnect.SetBounds(601, 78, 138, 34);
        btnDisconnect.Enabled = false;

        topPanel.Controls.Add(labelTitle);
        topPanel.Controls.Add(chipStatus);
        topPanel.Controls.Add(labelIp);
        topPanel.Controls.Add(fieldIp);
        topPanel.Controls.Add(labelPort);
        topPanel.Controls.Add(fieldPort);
        topPanel.Controls.Add(labelNick);
        topPanel.Controls.Add(fieldNick);
        topPanel.Controls.Add(btnConnect);
        topPanel.Controls.Add(btnDisconnect);
        topPanel.Controls.Add(topDivider);

        // ── Переписка и участники ────────────────────────────────────────────────
        shell.Name = "shell";
        shell.Dock = DockStyle.Fill;
        shell.ColumnCount = 2;
        shell.RowCount = 1;
        shell.BackColor = Theme.Canvas;
        shell.Padding = new Padding(16, 12, 16, 16);
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        cardTranscript.Name = "cardTranscript";
        cardTranscript.Dock = DockStyle.Fill;
        cardTranscript.Margin = new Padding(0, 0, 14, 0);

        conversationPanel.Name = "conversationPanel";
        conversationPanel.Dock = DockStyle.Fill;
        conversationPanel.BackColor = Theme.Surface;

        flowMessages.Name = "flowMessages";
        flowMessages.Dock = DockStyle.Fill;
        flowMessages.AutoScroll = true;
        flowMessages.FlowDirection = FlowDirection.TopDown;
        flowMessages.WrapContents = false;
        flowMessages.BackColor = Theme.Surface;
        flowMessages.Padding = new Padding(0, 2, 2, 2);
        flowMessages.Resize += flowMessages_Resize;

        emptyState.Name = "emptyState";
        emptyState.AutoSize = false;
        emptyState.Font = Theme.Small;
        emptyState.ForeColor = Theme.InkFaint;
        emptyState.TextAlign = ContentAlignment.MiddleCenter;
        emptyState.Text = "Сообщений пока нет";
        emptyState.Height = 28;
        flowMessages.Controls.Add(emptyState);

        composerDivider.Dock = DockStyle.Bottom;
        composerDivider.Height = 1;
        composerDivider.BackColor = Theme.LineSoft;

        composerPanel.Name = "composerPanel";
        composerPanel.Dock = DockStyle.Bottom;
        composerPanel.Size = new Size(1000, 88);
        composerPanel.BackColor = Theme.Surface;

        fieldInput.Name = "fieldInput";
        fieldInput.SetBounds(0, 0, 740, 58);
        fieldInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        textBoxInput = fieldInput.Input;
        textBoxInput.Name = "textBoxInput";
        textBoxInput.MaxLength = 4000;
        textBoxInput.PlaceholderText = "Сообщение";
        textBoxInput.KeyDown += textBoxInput_KeyDown;

        btnSend.Name = "btnSend";
        btnSend.Text = "Отправить";
        btnSend.Kind = ButtonKind.Primary;
        btnSend.SetBounds(876, 9, 124, 40);
        btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSend.Click += btnSend_Click;

        btnAttach.Name = "btnAttach";
        btnAttach.Text = "Изображение…";
        btnAttach.Kind = ButtonKind.Ghost;
        btnAttach.SetBounds(752, 9, 116, 40);
        btnAttach.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAttach.Click += btnAttach_Click;

        labelHint.AutoSize = true;
        labelHint.Name = "labelHint";
        labelHint.Font = Theme.Small;
        labelHint.ForeColor = Theme.InkFaint;
        labelHint.Text = "Enter отправляет, Shift+Enter переносит строку";
        labelHint.Location = new Point(2, 66);
        labelHint.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        composerPanel.Controls.Add(fieldInput);
        composerPanel.Controls.Add(btnSend);
        composerPanel.Controls.Add(btnAttach);
        composerPanel.Controls.Add(labelHint);

        conversationPanel.Controls.Add(flowMessages);
        conversationPanel.Controls.Add(composerDivider);
        conversationPanel.Controls.Add(composerPanel);

        cardTranscript.Controls.Add(conversationPanel);
        shell.Controls.Add(cardTranscript, 0, 0);

        railPanel.Name = "groupUsers";
        railPanel.Dock = DockStyle.Fill;
        railPanel.BackColor = Theme.Canvas;
        railPanel.Size = new Size(250, 500);
        railPanel.Padding = new Padding(0, 34, 0, 0);
        railPanel.Margin = new Padding(0);

        labelUsers.AutoSize = true;
        labelUsers.Name = "labelUsers";
        labelUsers.Font = Theme.SmallStrong;
        labelUsers.ForeColor = Theme.InkMuted;
        labelUsers.Text = "Участники";
        labelUsers.Location = new Point(0, 0);

        labelUsersCount.AutoSize = true;
        labelUsersCount.Name = "labelUsersCount";
        labelUsersCount.Font = Theme.Small;
        labelUsersCount.ForeColor = Theme.InkFaint;
        labelUsersCount.Text = "0";
        labelUsersCount.Location = new Point(232, 0);
        labelUsersCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        usersDivider.BackColor = Theme.LineSoft;
        usersDivider.SetBounds(0, 24, 250, 1);
        usersDivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        listUsers.Name = "listUsers";
        listUsers.Dock = DockStyle.Fill;

        railPanel.Controls.Add(labelUsers);
        railPanel.Controls.Add(labelUsersCount);
        railPanel.Controls.Add(usersDivider);
        railPanel.Controls.Add(listUsers);
        shell.Controls.Add(railPanel, 1, 0);

        btnConnect.Click += btnConnect_Click;
        btnDisconnect.Click += btnDisconnect_Click;

        Controls.Add(shell);
        Controls.Add(topPanel);

        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
