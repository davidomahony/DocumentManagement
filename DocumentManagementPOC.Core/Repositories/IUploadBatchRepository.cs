using DocumentManagementPOC.Core.Entites;

namespace DocumentManagementPOC.Core.Repositories
{
    public interface IUploadBatchRepository
    {
        UploadBatch Create(Guid projectId, string? note);

        UploadBatch? Get(Guid id);
    }
}
