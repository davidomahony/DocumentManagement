using DocumentManagementPOC.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Entites
{
    public class Project
    {
        public Guid Id { get; set; }
        public Guid DocumentId { get; set; }
        public int AttemptNo { get; set; }
        public string StagingKey { get; set; } = "";   // folder for blocks & committed
        public UploadStatus Status { get; set; }
        public DateTimeOffset StartedAt { get; set; }
        public DateTimeOffset? FinishedAt { get; set; }
    }
}
