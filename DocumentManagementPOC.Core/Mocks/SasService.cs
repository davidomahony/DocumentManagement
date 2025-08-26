using DocumentManagementPOC.Core.Entites;

namespace DocumentManagementPOC.Core.Mocks
{
    public sealed class SasService : ISasService
    {
        private readonly InMemoryStore memory;

        public SasService(InMemoryStore memory)
        {
            this.memory = memory;
        }

        public MockSas Mint(Guid documentId, Guid uploadId, TimeSpan ttl)
        {
            var token = Guid.NewGuid().ToString();
            var expires = DateTime.UtcNow.Add(ttl);
            memory.Sas[token] = new SasTicket { DocumentId = documentId, UploadId = uploadId, ExpiresAt = expires };
            return new MockSas { Token = token, ExpiresAt = expires };
        }

        public bool TryResolve(string token, out SasTicket ticket)
        {
            ticket = default!;
            if (!memory.Sas.TryGetValue(token, out var t)) return false;
            if (t.ExpiresAt < DateTime.UtcNow) return false;
            ticket = t; return true;
        }
    }
}
