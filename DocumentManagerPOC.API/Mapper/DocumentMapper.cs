using DocumentManagementPOC.Core.Entites;
using DocumentManagementPOC.Dtos.Document;

namespace DocumentManagerPOC.API.Mapper
{
    public static class DocumentMapping
    {
        public static DocumentDto ToDto(this Document d) => new DocumentDto
        {
            Id = d.Id,
            ProjectId = d.ProjectId,
            BatchId = d.BatchId,
            Path = d.Path,
            ExpectedBytes = d.ExpectedBytes,
            Status = d.Status,
            BlobKey = d.BlobKey,
            ContentSha256 = d.ContentSha256,
            DuplicateOf = d.DuplicateOf, 
            CreatedAt = d.CreatedAt
        };
    }

}
