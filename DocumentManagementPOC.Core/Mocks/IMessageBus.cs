using DocumentManagementPOC.Core.Entites;


namespace DocumentManagementPOC.Core.Mocks
{
    public interface IMessageBus
    {
        void Publish(string queue, BusMessage message);
        
        IAsyncEnumerable<BusMessage> Subscribe(string queue, CancellationToken ct);
    }
}
