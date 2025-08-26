using DocumentManagementPOC.Core.Entites;
using DocumentManagementPOC.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Repositories
{
    public interface IDocumentRepository
    {
        Document Create(Guid projectId, Guid batchId, string path, long expectedBtes);

        Document? Get(Guid id);
        void SetStatus(Guid id, DocumentStatus status);
        void SetBlobKey(Guid id, string blobKey);
        void SetHash(Guid id, string sha256);
        Document? TryGetReferenceByHash(Guid projectId, string sha256, Guid excludeId);
    }
}
