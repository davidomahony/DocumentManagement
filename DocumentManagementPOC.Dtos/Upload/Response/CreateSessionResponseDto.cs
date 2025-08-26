
namespace DocumentManagementPOC.Dtos.Upload.Response
{
    public class CreateSessionResponseDto
    {
        public Guid ProjectId { get; set; }

        public Guid DocumentId { get; set; }

        public Guid UploadId { get; set; }
        public Guid BatchId { get; set; }

        public string Token { get; set; }

        public DateTimeOffset ExpiresAt { get; set; }

        public string BlockIdPattern { get; set; }

        public EndpointsDto Endpoints { get; set; }
    }

    public class EndpointsDto
    {
        public string PutUrl { get; set; }

        public string ListUrl { get; set; }

        public string CommitUrl { get; set; }
    }
}
