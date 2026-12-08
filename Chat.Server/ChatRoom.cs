using Chat.Protocol;

namespace Chat.Server;

internal sealed class ChatRoom(HistoryStore history)
{
    private readonly object sync = new();
    private readonly Dictionary<string, ChatSession> users = new(StringComparer.OrdinalIgnoreCase);

    public string? Join(ChatSession session, string? requestedName, out ChatMessage[] snapshot)
    {
        snapshot = [];
        string name = requestedName?.Trim() ?? "";
        if (name.Length is < 1 or > 32 || name.Any(char.IsControl))
            return "Введите имя длиной от 1 до 32 символов.";

        lock (sync)
        {
            if (!users.TryAdd(name, session))
                return "Это имя уже занято.";

            session.Name = name;
            snapshot = [.. history.Messages];
            Announce($"Пользователь {name} подключился.");
            return null;
        }
    }

    public void Leave(ChatSession session)
    {
        lock (sync)
        {
            if (session.Name.Length > 0 && users.Remove(session.Name))
                Announce($"Пользователь {session.Name} вышел.");
        }
    }

    private void Announce(string text)
    {
        Broadcast(new(FrameType.System, Text: text, Timestamp: DateTimeOffset.UtcNow));
        Broadcast(new(FrameType.Users, Users: users.Keys.Order(StringComparer.OrdinalIgnoreCase).ToArray()));
    }

    private void Broadcast(WireFrame frame, ChatSession? author = null)
    {
        foreach (ChatSession user in users.Values)
            user.Enqueue(frame with { CanModify = user == author });
    }

    public void Apply(ChatSession session, WireFrame frame)
    {
        lock (sync)
        {
            try
            {
                switch (frame.Type)
                {
                    case FrameType.SendText when ChatRules.IsValidText(frame.Text):
                        Add(session, frame.Text!.Trim(), null);
                        break;
                    case FrameType.SendImage when ChatRules.IsValidImage(frame.Image):
                        Add(session, null, frame.Image);
                        break;
                    case FrameType.Edit when ChatRules.IsValidText(frame.Text):
                    case FrameType.Delete:
                        Modify(session, frame);
                        break;
                    case FrameType.SendText or FrameType.Edit:
                        Error(session, $"Введите текст длиной до {Wire.MaxTextLength} символов.");
                        break;
                    case FrameType.SendImage:
                        Error(session, "Выберите PNG или JPEG размером до 5 МБ.");
                        break;
                    default:
                        Error(session, "Неизвестная команда.");
                        break;
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Console.Error.WriteLine($"Ошибка сохранения истории: {exception.Message}");
                Error(session, "Серверу не удалось сохранить изменение.");
            }
        }
    }

    private void Add(ChatSession author, string? text, ChatImage? image)
    {
        var message = new ChatMessage(Guid.NewGuid(), author.Name, DateTimeOffset.UtcNow, text, image);
        history.Save([.. history.Messages, message]);
        author.OwnedMessages.Add(message.Id);
        Broadcast(new(FrameType.Add, Message: message), author);
    }

    private void Modify(ChatSession author, WireFrame frame)
    {
        int index = author.OwnedMessages.Contains(frame.Id)
            ? history.Messages.FindIndex(message => message.Id == frame.Id)
            : -1;
        if (index < 0)
        {
            Error(author, "Можно изменять только свои сообщения, отправленные в текущем подключении.");
            return;
        }

        List<ChatMessage> next = [.. history.Messages];
        if (frame.Type == FrameType.Delete)
        {
            next.RemoveAt(index);
            history.Save(next);
            author.OwnedMessages.Remove(frame.Id);
            Broadcast(new(FrameType.Deleted, Id: frame.Id));
            return;
        }

        if (next[index].Image is not null)
        {
            Error(author, "Редактирование доступно для текстовых сообщений.");
            return;
        }

        ChatMessage edited = next[index] with { Text = frame.Text!.Trim(), EditedAt = DateTimeOffset.UtcNow };
        next[index] = edited;
        history.Save(next);
        Broadcast(new(FrameType.Edited, Message: edited));
    }

    private static void Error(ChatSession session, string text) =>
        session.Enqueue(new(FrameType.Error, Text: text));
}
