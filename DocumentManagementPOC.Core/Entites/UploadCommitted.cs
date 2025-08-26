

namespace DocumentManagementPOC.Core.Entites
{
    public class UploadCommitted
    {
        public Guid DocumentId { get; set; }
        public Guid ProjectId { get; set; }
        public Guid UploadId { get; set; }
        public string BlobKey { get; set; }
    }
}
