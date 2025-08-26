using DocumentManagementPOC.Core.Entites;
using DocumentManagementPOC.Core.Enums;

namespace DocumentManagementPOC.Core.Repositories
{
    public class UploadRepository : IUploadRepository
    {
        private readonly InMemoryStore memoryStpore;

        public UploadRepository(InMemoryStore memoryStpore)
        {
            this.memoryStpore = memoryStpore;
        }

        public Upload CreateAttempt(Guid documentId)
        {
            var attemptNo = memoryStpore.Uploads.Values.Count(u => u.DocumentId == documentId) + 1;

            var u = new Upload { Id = Guid.NewGuid(), DocumentId = documentId, AttemptNo = attemptNo, Status = UploadStatus.Init, StartedAt = DateTime.UtcNow };
            
            memoryStpore.Uploads[u.Id] = u; return u;
        }

        public Upload? Get(Guid id) => memoryStpore.Uploads.TryGetValue(id, out var u) ? u : null;

        public void SetStatus(Guid id, UploadStatus status) 
        { 
            if (memoryStpore.Uploads.TryGetValue(id, out var u)) 
                u.Status = status; 
        }
    }
}
