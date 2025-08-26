

using DocumentManagementPOC.Core.Enums;

namespace DocumentManagementPOC.Dtos.Document
{
    public class DocumentDto
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid BatchId { get; set; }
        public string Path { get; set; } = "";
        public long ExpectedBytes { get; set; }
        public DocumentStatus Status { get; set; }
        public string? BlobKey { get; set; }
        public string? ContentSha256 { get; set; }
        public Guid? DuplicateOf { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
