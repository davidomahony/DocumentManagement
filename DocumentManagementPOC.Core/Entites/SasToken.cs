using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Entites
{
    public sealed class MockSas
    {
        public string Token { get; set; } 
        public DateTimeOffset ExpiresAt { get; set; }
        public string PutBlockUrl { get; set; } 
        public string ListBlocksUrl { get; set; } 
        public string CommitUrl { get; set; } 
    }

    public sealed class SasTicket
    {
        public Guid DocumentId { get; set; }
        public Guid UploadId { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }
    }
}
