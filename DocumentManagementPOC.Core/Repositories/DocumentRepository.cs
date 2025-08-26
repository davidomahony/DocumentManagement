using DocumentManagementPOC.Core.Entites;
using DocumentManagementPOC.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly InMemoryStore memoryStore;

        public DocumentRepository(InMemoryStore memoryStore)
        {
            this.memoryStore = memoryStore;
        }

        public Document Create(Guid projectId, Guid batchId, string path, long expectedBytes)
        {
            var d = new Document
            {
                Id = Guid.NewGuid(),
                ProjectId = projectId,
                BatchId = batchId,
                Path = path.Trim(),
                ExpectedBytes = expectedBytes,
                Status = DocumentStatus.Planned,
                CreatedAt = DateTime.UtcNow
            };
            this.memoryStore.Documents[d.Id] = d; 
            
            return d;
        }

        public Document? Get(Guid id) => this.memoryStore.Documents.TryGetValue(id, out var d) ? d : null;

        public void SetStatus(Guid id, DocumentStatus status) 
        { 
            if (this.memoryStore.Documents.TryGetValue(id, out var d)) 
                d.Status = status; 
        }

        public void SetBlobKey(Guid id, string blobKey) 
        { 
            if (this.memoryStore.Documents.TryGetValue(id, out var d)) 
                d.BlobKey = blobKey; 
        
        }
        public void SetHash(Guid id, string sha256) 
        {
            if (this.memoryStore.Documents.TryGetValue(id, out var d))
                d.ContentSha256 = sha256; 
        }

        public Document? TryGetReferenceByHash(Guid projectId, string sha256, Guid excludeId)
            => this.memoryStore.Documents.Values
               .Where(x => x.ProjectId == projectId && x.Id != excludeId && x.ContentSha256 == sha256 && x.DuplicateOf == null)
               .OrderBy(x => x.CreatedAt).FirstOrDefault();
    }
}
