using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Entites
{
    public class BusMessage
    {
        public string Type { get; set; } 
        public string CorrelationId { get; set; } 
        public object Body { get; set; } = new();
    }
}
