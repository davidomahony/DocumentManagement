using DocumentManagementPOC.Core.Entites;
using DocumentManagementPOC.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Repositories
{
    public interface IUploadRepository
    {
        Upload CreateAttempt(Guid documentId);

        Upload? Get(Guid id);

        void SetStatus(Guid id, UploadStatus status);
    }
}
