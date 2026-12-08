using System.Text.Json;
using Chat.Protocol;

namespace Chat.Server;

internal sealed class HistoryStore
{
    public HistoryStore(string path)
    {
        Path = System.IO.Path.GetFullPath(path);
        if (!File.Exists(Path))
        {
            Messages = [];
            return;
        }

        using var stream = File.OpenRead(Path);
        Messages = JsonSerializer.Deserialize<List<ChatMessage>>(stream)
            ?? throw new InvalidDataException("Файл истории пуст.");
    }

    private string Path { get; }
    public List<ChatMessage> Messages { get; private set; }

    public void Save(List<ChatMessage> next)
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
        string temporary = Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = File.Create(temporary))
            {
                JsonSerializer.Serialize(stream, next);
                stream.Flush(flushToDisk: true);
            }

            File.Move(temporary, Path, overwrite: true);
            Messages = next;
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }
}
