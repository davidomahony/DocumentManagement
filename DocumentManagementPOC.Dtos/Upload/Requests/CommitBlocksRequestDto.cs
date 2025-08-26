namespace DocumentManagementPOC.Dtos.Upload.Requests
{
    public class CommitBlocksRequestDto
    { 
        public string[] BlockIds { get; set; } = Array.Empty<string>(); 
    }
}
