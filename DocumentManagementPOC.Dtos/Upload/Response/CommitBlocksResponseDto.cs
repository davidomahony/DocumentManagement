
namespace DocumentManagementPOC.Dtos.Upload.Response
{
    public sealed class CommitBlocksResponseDto
    {
        public Guid DocumentId { get; set; }

        public Guid UploadId { get; set; }

        public long CommittedBytes { get; set; }
    }
}
