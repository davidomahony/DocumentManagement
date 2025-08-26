using DocumentManagementPOC.Core.Entites;


namespace DocumentManagementPOC.Core.Mocks
{
    public class MessageBus : IMessageBus
    {
        private readonly InMemoryStore memoryStore;

        public MessageBus(InMemoryStore mem) 
            => memoryStore = mem;

        public void Publish(string queue, BusMessage message) 
            => memoryStore.Publish(queue, message);

        public async IAsyncEnumerable<BusMessage> Subscribe(string queue, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
        {
            var reader = memoryStore.GetReader(queue);

            while (!ct.IsCancellationRequested && await reader.WaitToReadAsync(ct))
                while (reader.TryRead(out var msg)) yield return msg;
        }
    }
}
