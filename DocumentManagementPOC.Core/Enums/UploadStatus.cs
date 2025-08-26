using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Enums
{
    public enum UploadStatus 
    { 
        Init, 
        Running,
        Succeeded, 
        Failed, 
        Canceled 
    }
}
