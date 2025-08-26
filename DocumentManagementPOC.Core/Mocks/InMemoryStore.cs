using DocumentManagementPOC.Core.Entites;
using System.Collections.Concurrent;
using System.Threading.Channels;

namespace DocumentManagementPOC.Core;
public sealed class InMemoryStore
{
    public ConcurrentDictionary<Guid, Document> Documents { get; } = new();
    public ConcurrentDictionary<Guid, Upload> Uploads { get; } = new();
    public ConcurrentDictionary<Guid, UploadBatch> Batches { get; } = new();
    public ConcurrentDictionary<string, SasTicket> Sas { get; } = new();
    public ConcurrentDictionary<Guid, ConcurrentDictionary<string, byte[]>> Blocks { get; } = new();
    public ConcurrentDictionary<Guid, byte[]> Committed { get; } = new();
    private readonly ConcurrentDictionary<string, Channel<BusMessage>> queues = new();

    public ChannelReader<BusMessage> GetReader(string queue)
    {
        var ch = queues.GetOrAdd(queue, _ => Channel.CreateUnbounded<BusMessage>());
        return ch.Reader;
    }
    public void Publish(string queue, BusMessage msg)
    {
        var ch = queues.GetOrAdd(queue, _ => Channel.CreateUnbounded<BusMessage>());
        ch.Writer.TryWrite(msg);
    }
}
