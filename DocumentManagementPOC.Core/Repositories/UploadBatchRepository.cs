using DocumentManagementPOC.Core.Entites;

namespace DocumentManagementPOC.Core.Repositories
{
    public class UploadBatchRepository : IUploadBatchRepository
    {
        private readonly InMemoryStore mem;

        public UploadBatchRepository(InMemoryStore mem)
        {
            this.mem = mem;
        }

        public UploadBatch Create(Guid projectId, string? note)
        {
            var b = new UploadBatch 
            { 
                Id = Guid.NewGuid(), 
                ProjectId = projectId, 
                Note = note, 
                CreatedAt = DateTime.UtcNow
            };
            mem.Batches[b.Id] = b; return b;
        }

        public UploadBatch? Get(Guid id) => mem.Batches.TryGetValue(id, out var b) ? b : null;
    }
}
