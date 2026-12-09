using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using Chat.Client.Core;
using Chat.Protocol;

namespace Chat.Client;

public partial class Form1 : Form
{
    private static readonly Size ThumbnailLimit = new(300, 210);

    private readonly IChatClient client;
    private readonly Dictionary<Guid, MessageView> messageViews = [];
    private readonly List<Control> notices = [];

    private string userName = "";
    private bool connected;
    private bool connecting;
    private bool disconnecting;
    private bool closing;
    private bool refreshingScrollbars;
    private bool scrollQueued;

    public Form1(IChatClient client)
    {
        this.client = client;

        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        InitializeComponent();

        // Подписка до первого подключения: серверные события приходят из фонового потока.
        client.Received += OnReceived;
        UpdateControls();
        UpdateEmptyState();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        textBoxNick.Focus();
    }

    protected override async void OnFormClosing(FormClosingEventArgs e)
    {
        if (closing)
        {
            base.OnFormClosing(e);
            return;
        }

        e.Cancel = true;
        closing = true;
        client.Received -= OnReceived;

        try
        {
            await client.DisposeAsync();
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or ObjectDisposedException)
        {
        }

        Close();
    }

    // События клиента приходят из фонового потока: передаём их в поток формы и сразу выходим.
    private void OnReceived(ChatEvent update)
    {
        if (IsDisposed || closing)
            return;

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(() => OnReceived(update));
            }
            catch (Exception exception) when (exception is InvalidOperationException or ObjectDisposedException)
            {
            }

            return;
        }

        HandleEvent(update);
    }

    private void HandleEvent(ChatEvent update)
    {
        if (IsDisposed || closing)
            return;

        switch (update)
        {
            case Connected joined:
                userName = joined.UserName;
                listUsers.Self = userName;
                listUsers.Invalidate();
                ClearConversation();
                listUsers.Items.Clear();
                labelUsersCount.Text = "0";
                connected = true;
                SetStatus($"Подключено как {userName}", StatusKind.Ok);
                UpdateControls();
                textBoxInput.Focus();
                break;

            case Disconnected gone:
                connected = false;
                listUsers.Items.Clear();
                listUsers.Self = "";
                labelUsersCount.Text = "0";
                UpdateControls();
                if (gone.Reason is null)
                {
                    SetStatus("Вы отключились", StatusKind.Idle);
                }
                else
                {
                    SetStatus("Соединение потеряно", StatusKind.Bad);
                    AddNotice(gone.Reason, error: true);
                }

                break;

            case MessageAdded added:
                AddMessage(added.Message, added.CanModify);
                break;

            case MessageEdited edited when messageViews.TryGetValue(edited.Message.Id, out MessageView? view):
                view.ShowMessage(edited.Message, view.CanModify, IsMentioned(edited.Message), IsOwn(edited.Message));
                break;

            case MessageDeleted deleted:
                RemoveMessage(deleted.Id);
                break;

            case UsersChanged users:
                listUsers.BeginUpdate();
                try
                {
                    listUsers.Items.Clear();
                    foreach (string user in users.Users)
                        listUsers.Items.Add(user);
                }
                finally
                {
                    listUsers.EndUpdate();
                }

                labelUsersCount.Text = users.Users.Count.ToString();
                break;

            case SystemMessage system:
                AddNotice(system.Text, error: false, system.Timestamp);
                break;

            case ChatError error:
                SetStatus(error.Text, StatusKind.Bad);
                AddNotice($"Сервер: {error.Text}", error: true);
                break;
        }
    }

    private void AddMessage(ChatMessage message, bool canModify)
    {
        if (messageViews.ContainsKey(message.Id))
            return;

        var view = new MessageView(message.Id, RequestEdit, RequestDelete, RequestSaveImage);
        view.ShowMessage(message, canModify, IsMentioned(message), IsOwn(message));
        view.Width = MessageWidth();
        messageViews[message.Id] = view;
        flowMessages.Controls.Add(view);
        AlignConversation();
        UpdateEmptyState();

        if (message.Image is { } image)
            _ = LoadThumbnailAsync(view, image);

        ScrollToEnd();
    }

    private void RemoveMessage(Guid id)
    {
        if (!messageViews.Remove(id, out MessageView? view))
            return;

        flowMessages.Controls.Remove(view);
        view.Dispose();
        AlignConversation();
        UpdateEmptyState();
    }

    private void ClearConversation()
    {
        foreach (MessageView view in messageViews.Values)
        {
            flowMessages.Controls.Remove(view);
            view.Dispose();
        }

        messageViews.Clear();

        foreach (Control notice in notices)
        {
            flowMessages.Controls.Remove(notice);
            notice.Dispose();
        }

        notices.Clear();
        AlignConversation();
        UpdateEmptyState();
    }

    private void AddNotice(string text, bool error, DateTimeOffset timestamp = default)
    {
        var label = new Label
        {
            Name = "notice",
            AutoSize = false,
            Width = MessageWidth(),
            Height = 24,
            Font = Theme.Small,
            ForeColor = error ? Theme.Danger : Theme.InkFaint,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 2, 0, 6),
            UseMnemonic = false,
            Text = timestamp == default ? text : $"{timestamp.ToLocalTime():HH:mm}  {text}"
        };

        notices.Add(label);
        flowMessages.Controls.Add(label);
        AlignConversation();
        UpdateEmptyState();
        ScrollToEnd();
    }

    private void UpdateEmptyState()
    {
        bool empty = messageViews.Count == 0 && notices.Count == 0;
        if (emptyState.Visible == empty)
            return;

        emptyState.Visible = empty;
        if (empty)
        {
            emptyState.Width = MessageWidth();
            emptyState.Height = 32;
        }

        AlignConversation();
    }

    // Короткая переписка прижимается к композеру, как в мессенджере; пустой экран держит текст по центру.
    private void AlignConversation()
    {
        if (!flowMessages.IsHandleCreated)
            return;

        int content = 0;
        foreach (Control control in flowMessages.Controls)
        {
            if (control.Visible)
                content += control.Height + control.Margin.Vertical;
        }

        int available = flowMessages.ClientSize.Height;
        int spacer = emptyState.Visible
            ? Math.Max(0, (available - content) / 2)
            : Math.Max(0, available - content - 4);

        if (Math.Abs(flowMessages.Padding.Top - spacer) > 1)
            flowMessages.Padding = new Padding(0, spacer, 2, 2);
    }

    private void flowMessages_Resize(object? sender, EventArgs e)
    {
        int previousOffset = -flowMessages.AutoScrollPosition.Y;
        int previousMax = Math.Max(0, flowMessages.VerticalScroll.Maximum - flowMessages.ClientSize.Height);
        bool wasAtBottom = previousOffset >= previousMax - 8;

        int width = MessageWidth();
        foreach (MessageView view in messageViews.Values)
            view.Width = width;

        foreach (Control notice in notices)
        {
            notice.Width = width;
            notice.Height = 24;
        }

        if (emptyState.Visible)
        {
            emptyState.Width = width;
            emptyState.Height = 32;
        }

        AlignConversation();
        HideStaleHorizontalScrollbar();

        if (wasAtBottom)
            ScrollToEnd();
        else if (previousOffset > 0)
            flowMessages.AutoScrollPosition = new Point(0, previousOffset);
    }

    // FlowLayoutPanel иногда оставляет горизонтальную полосу после появления вертикальной.
    private void HideStaleHorizontalScrollbar()
    {
        if (refreshingScrollbars || !flowMessages.IsHandleCreated || !flowMessages.HorizontalScroll.Visible)
            return;

        refreshingScrollbars = true;
        try
        {
            flowMessages.AutoScroll = false;
            flowMessages.AutoScroll = true;
        }
        finally
        {
            refreshingScrollbars = false;
        }
    }

    private int MessageWidth() =>
        Math.Max(220, flowMessages.ClientSize.Width - flowMessages.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 8);

    private void ScrollToEnd()
    {
        if (scrollQueued || !IsHandleCreated)
            return;

        scrollQueued = true;
        BeginInvoke(new Action(() =>
        {
            scrollQueued = false;
            ScrollConversationToEnd();
        }));
    }

    private void ScrollConversationToEnd()
    {
        if (flowMessages.Controls.Count == 0 || flowMessages.IsDisposed)
            return;

        flowMessages.PerformLayout();
        HideStaleHorizontalScrollbar();
        flowMessages.PerformLayout();

        // Опираемся на реальные границы последнего контрола: они уже учитывают текущую прокрутку.
        Control? last = null;
        foreach (Control control in flowMessages.Controls)
        {
            if (control.Visible)
                last = control;
        }

        if (last is null)
            return;

        int currentOffset = -flowMessages.AutoScrollPosition.Y;
        int overflow = last.Bottom + last.Margin.Bottom + flowMessages.Padding.Bottom - flowMessages.ClientSize.Height;
        int target = currentOffset + overflow;

        if (target <= 0)
            return;

        flowMessages.AutoScrollPosition = new Point(0, target);

        // Если диапазон прокрутки ещё не пересчитан, досылаем позицию нативным сообщением.
        if (flowMessages.AutoScrollPosition.Y == 0)
            SendMessage(flowMessages.Handle, WmVerticalScroll, (IntPtr)ScrollBottom, IntPtr.Zero);
    }

    private const int WmVerticalScroll = 0x0115;
    private const int ScrollBottom = 7;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

    private async Task LoadThumbnailAsync(MessageView view, ChatImage image)
    {
        Image? thumbnail = null;
        try
        {
            thumbnail = await Task.Run(() => CreateThumbnail(image.Content));
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or OutOfMemoryException or ExternalException)
        {
            thumbnail = null;
        }

        if (view.IsDisposed)
        {
            thumbnail?.Dispose();
            return;
        }

        if (thumbnail is null)
        {
            view.ShowImageError();
            AlignConversation();
            ScrollToEnd();
            return;
        }

        view.SetThumbnail(thumbnail);

        // Миниатюра меняет высоту карточки — пересчитываем выравнивание и прокрутку.
        AlignConversation();
        ScrollToEnd();
    }

    private static Image CreateThumbnail(byte[] content)
    {
        using var stream = new MemoryStream(content, writable: false);
        using var source = Image.FromStream(stream);

        Size size = FitWithin(source.Size, ThumbnailLimit);
        var thumbnail = new Bitmap(size.Width, size.Height);
        try
        {
            using Graphics graphics = Graphics.FromImage(thumbnail);
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            graphics.DrawImage(source, new Rectangle(Point.Empty, size));
        }
        catch
        {
            thumbnail.Dispose();
            throw;
        }

        return thumbnail;
    }

    private static Size FitWithin(Size source, Size limit)
    {
        double scale = Math.Min((double)limit.Width / source.Width, (double)limit.Height / source.Height);
        if (scale >= 1 || scale <= 0)
            return new Size(Math.Max(1, source.Width), Math.Max(1, source.Height));

        return new Size(
            Math.Max(1, (int)Math.Round(source.Width * scale)),
            Math.Max(1, (int)Math.Round(source.Height * scale)));
    }

    private async void RequestEdit(Guid id)
    {
        if (!messageViews.TryGetValue(id, out MessageView? view) || view.Message is not { } message)
            return;

        using var dialog = new EditMessageForm(message.Text ?? string.Empty);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        await RunAsync(() => client.EditAsync(id, dialog.MessageText));
    }

    private async void RequestDelete(Guid id)
    {
        await RunAsync(() => client.DeleteAsync(id));
    }

    private void RequestSaveImage(Guid id)
    {
        if (!messageViews.TryGetValue(id, out MessageView? view) || view.Message?.Image is not { } image)
            return;

        using var dialog = new SaveFileDialog
        {
            Title = "Сохранить изображение",
            FileName = Path.GetFileName(image.FileName),
            Filter = "Изображение|*.png;*.jpg;*.jpeg|Все файлы|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            File.WriteAllBytes(dialog.FileName, image.Content);
            SetStatus($"Изображение сохранено: {Path.GetFileName(dialog.FileName)}", StatusKind.Idle);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            SetStatus("Не удалось сохранить файл: " + exception.Message, StatusKind.Bad);
        }
    }

    private async void btnConnect_Click(object? sender, EventArgs e)
    {
        if (connecting || connected)
            return;

        string address = textBoxIp.Text.Trim();
        if (!IPAddress.TryParse(address, out _))
        {
            SetStatus("Введите IPv4-адрес сервера", StatusKind.Bad);
            textBoxIp.Focus();
            return;
        }

        if (!int.TryParse(textBoxPort.Text.Trim(), out int port) || port is < 1 or > 65535)
        {
            SetStatus("Порт от 1 до 65535", StatusKind.Bad);
            textBoxPort.Focus();
            return;
        }

        string name = textBoxNick.Text.Trim();
        if (name.Length == 0)
        {
            SetStatus("Введите ник", StatusKind.Bad);
            textBoxNick.Focus();
            return;
        }

        if (name.Length > 32)
        {
            SetStatus("Ник длиннее 32 символов", StatusKind.Bad);
            textBoxNick.Focus();
            return;
        }

        connecting = true;
        UpdateControls();
        SetStatus("Подключение…", StatusKind.Warn);
        try
        {
            await client.ConnectAsync(address, port, name);
        }
        catch (Exception exception) when (exception is IOException or ArgumentException or InvalidOperationException or TimeoutException or SocketException)
        {
            SetStatus(exception.Message, StatusKind.Bad);
        }
        finally
        {
            connecting = false;
            UpdateControls();
        }
    }

    private async void btnDisconnect_Click(object? sender, EventArgs e)
    {
        if (disconnecting || !connected)
            return;

        disconnecting = true;
        UpdateControls();
        try
        {
            await client.DisconnectAsync();
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or ObjectDisposedException)
        {
            SetStatus(exception.Message, StatusKind.Bad);
        }
        finally
        {
            disconnecting = false;
            UpdateControls();
        }
    }

    private async Task SendTextAsync()
    {
        if (!connected)
            return;

        string text = textBoxInput.Text;
        if (!ChatRules.IsValidText(text))
        {
            SetStatus($"Введите текст до {Wire.MaxTextLength} символов", StatusKind.Bad);
            textBoxInput.Focus();
            return;
        }

        if (await RunAsync(() => client.SendAsync(text)))
        {
            textBoxInput.Clear();
            textBoxInput.Focus();
        }
    }

    private async Task<bool> RunAsync(Func<Task> action)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception exception) when (exception is
            IOException or InvalidOperationException or ArgumentException or
            TimeoutException or ObjectDisposedException or SocketException)
        {
            SetStatus(exception.Message, StatusKind.Bad);
            AddNotice(exception.Message, error: true);
            return false;
        }
    }

    private async void btnSend_Click(object? sender, EventArgs e) => await SendTextAsync();

    private async void textBoxInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Shift)
            return;

        e.SuppressKeyPress = true;
        e.Handled = true;
        await SendTextAsync();
    }

    private async void btnAttach_Click(object? sender, EventArgs e)
    {
        if (!connected)
            return;

        using var dialog = new OpenFileDialog
        {
            Title = "Выберите изображение",
            Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        string path = dialog.FileName;
        byte[] content;
        try
        {
            if (new FileInfo(path).Length > Wire.MaxImageBytes)
            {
                SetStatus($"Файл больше {Wire.MaxImageBytes / (1024 * 1024)} МБ", StatusKind.Bad);
                return;
            }

            content = await File.ReadAllBytesAsync(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            SetStatus("Не удалось прочитать файл: " + exception.Message, StatusKind.Bad);
            return;
        }

        var image = new ChatImage(System.IO.Path.GetFileName(path), content);
        if (!ChatRules.IsValidImage(image))
        {
            SetStatus("Поддерживаются PNG и JPEG до 5 МБ", StatusKind.Bad);
            return;
        }

        await RunAsync(() => client.SendImageAsync(image));
    }

    private void UpdateControls()
    {
        bool idle = !connected && !connecting;

        fieldIp.Enabled = idle;
        fieldPort.Enabled = idle;
        fieldNick.Enabled = idle;
        btnConnect.Enabled = idle;
        btnDisconnect.Enabled = connected && !disconnecting;
        textBoxInput.Enabled = connected;
        btnSend.Enabled = connected;
        btnAttach.Enabled = connected;
    }

    private bool IsMentioned(ChatMessage message) => Mentions.Contains(message.Text, userName);

    private bool IsOwn(ChatMessage message) =>
        userName.Length > 0 && string.Equals(message.Sender, userName, StringComparison.OrdinalIgnoreCase);

    private void SetStatus(string text, StatusKind kind) => chipStatus.SetStatus(text, kind);
}
