using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Entites
{
    public class UploadBatch
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public string? Note { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
