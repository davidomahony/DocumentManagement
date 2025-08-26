namespace DocumentManagementPOC.Dtos.Upload.Requests
{
    public class CreateSessionRequestDto
    { 
        public Guid ProjectId { get; set; } 

        public string Path { get; set; }
        
        public long ExpectedBytes { get; set; } 
    }
}
