namespace Chat.Client;

partial class Form1
{
    private readonly System.ComponentModel.IContainer components = new System.ComponentModel.Container();
    private readonly Panel topPanel = new();
    private readonly Label labelIp = new();
    private readonly TextBox textBoxIp = new();
    private readonly Label labelPort = new();
    private readonly TextBox textBoxPort = new();
    private readonly Label labelNick = new();
    private readonly TextBox textBoxNick = new();
    private readonly Button btnConnect = new();
    private readonly Button btnDisconnect = new();
    private readonly Label labelStatus = new();
    private readonly SplitContainer split = new();
    private readonly FlowLayoutPanel flowMessages = new();
    private readonly GroupBox groupUsers = new();
    private readonly ListBox listUsers = new();
    private readonly Panel bottomPanel = new();
    private readonly TextBox textBoxInput = new();
    private readonly Button btnSend = new();
    private readonly Button btnAttach = new();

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

        ClientSize = new Size(1000, 700);
        MinimumSize = new Size(900, 600);
        Text = "Сетевой чат";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;

        // Верхняя панель: параметры подключения и состояние.
        topPanel.Dock = DockStyle.Top;
        topPanel.Height = 78;

        labelIp.AutoSize = true;
        labelIp.Name = "labelIp";
        labelIp.Text = "IPv4:";
        labelIp.Location = new Point(12, 20);

        textBoxIp.Name = "textBoxIp";
        textBoxIp.Text = "127.0.0.1";
        textBoxIp.SetBounds(58, 16, 124, 23);

        labelPort.AutoSize = true;
        labelPort.Name = "labelPort";
        labelPort.Text = "Порт:";
        labelPort.Location = new Point(194, 20);

        textBoxPort.Name = "textBoxPort";
        textBoxPort.Text = "5050";
        textBoxPort.SetBounds(240, 16, 64, 23);

        labelNick.AutoSize = true;
        labelNick.Name = "labelNick";
        labelNick.Text = "Ник:";
        labelNick.Location = new Point(316, 20);

        textBoxNick.Name = "textBoxNick";
        textBoxNick.MaxLength = 32;
        textBoxNick.SetBounds(352, 16, 150, 23);

        btnConnect.Name = "btnConnect";
        btnConnect.Text = "Подключиться";
        btnConnect.SetBounds(516, 14, 126, 28);

        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Text = "Отключиться";
        btnDisconnect.SetBounds(650, 14, 126, 28);

        labelStatus.AutoSize = true;
        labelStatus.Name = "labelStatus";
        labelStatus.Text = "Не подключено";
        labelStatus.ForeColor = Color.DimGray;
        labelStatus.Location = new Point(12, 52);

        topPanel.Controls.Add(labelIp);
        topPanel.Controls.Add(textBoxIp);
        topPanel.Controls.Add(labelPort);
        topPanel.Controls.Add(textBoxPort);
        topPanel.Controls.Add(labelNick);
        topPanel.Controls.Add(textBoxNick);
        topPanel.Controls.Add(btnConnect);
        topPanel.Controls.Add(btnDisconnect);
        topPanel.Controls.Add(labelStatus);

        // Переписка и список участников.
        split.Dock = DockStyle.Fill;
        split.Size = new Size(1000, 522);
        split.Orientation = Orientation.Vertical;
        split.SplitterWidth = 6;
        split.Panel1MinSize = 420;
        split.Panel2MinSize = 190;
        split.SplitterDistance = 770;
        split.FixedPanel = FixedPanel.Panel2;

        flowMessages.Name = "flowMessages";
        flowMessages.Dock = DockStyle.Fill;
        flowMessages.AutoScroll = true;
        flowMessages.FlowDirection = FlowDirection.TopDown;
        flowMessages.WrapContents = false;
        flowMessages.BackColor = Color.White;
        flowMessages.Padding = new Padding(8, 8, 4, 8);
        flowMessages.Resize += flowMessages_Resize;
        split.Panel1.Controls.Add(flowMessages);

        groupUsers.Name = "groupUsers";
        groupUsers.Dock = DockStyle.Fill;
        groupUsers.Text = "Участники";
        groupUsers.Padding = new Padding(8);
        listUsers.Name = "listUsers";
        listUsers.Dock = DockStyle.Fill;
        listUsers.IntegralHeight = false;
        groupUsers.Controls.Add(listUsers);
        split.Panel2.Controls.Add(groupUsers);

        // Нижняя панель: ввод и отправка.
        // Размер выставляем до добавления детей, иначе Anchor считает отступы от ширины по умолчанию.
        bottomPanel.Dock = DockStyle.Bottom;
        bottomPanel.Size = new Size(1000, 92);

        textBoxInput.Name = "textBoxInput";
        textBoxInput.Multiline = true;
        textBoxInput.ScrollBars = ScrollBars.Vertical;
        textBoxInput.MaxLength = 4000;
        textBoxInput.SetBounds(12, 10, 852, 70);
        textBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        textBoxInput.KeyDown += textBoxInput_KeyDown;

        btnSend.Name = "btnSend";
        btnSend.Text = "Отправить";
        btnSend.SetBounds(876, 10, 112, 32);
        btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSend.Click += btnSend_Click;

        btnAttach.Name = "btnAttach";
        btnAttach.Text = "Изображение…";
        btnAttach.SetBounds(876, 50, 112, 30);
        btnAttach.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAttach.Click += btnAttach_Click;

        bottomPanel.Controls.Add(textBoxInput);
        bottomPanel.Controls.Add(btnSend);
        bottomPanel.Controls.Add(btnAttach);

        btnConnect.Click += btnConnect_Click;
        btnDisconnect.Click += btnDisconnect_Click;

        // Порядок важен: панель с Dock.Fill добавляется первой.
        Controls.Add(split);
        Controls.Add(bottomPanel);
        Controls.Add(topPanel);

        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
