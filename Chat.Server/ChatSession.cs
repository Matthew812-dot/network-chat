using System.Threading.Channels;
using Chat.Protocol;

namespace Chat.Server;

internal sealed class ChatSession(CancellationTokenSource lifetime)
{
    public string Name { get; set; } = "";
    public HashSet<Guid> OwnedMessages { get; } = [];

    public Channel<WireFrame> Outgoing { get; } = Channel.CreateBounded<WireFrame>(
        new BoundedChannelOptions(64)
        {
            SingleReader = true,
            SingleWriter = true,
            FullMode = BoundedChannelFullMode.Wait
        });

    // Room calls this under its lock, so all clients see changes in the same order.
    public void Enqueue(WireFrame frame)
    {
        if (!Outgoing.Writer.TryWrite(frame))
            lifetime.Cancel();
    }
}
