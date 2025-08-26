using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Dtos.Upload.Response
{
    public class ListBlocksResponseDto
    {
        public List<BlockDto> Blocks { get; set; } = [];
    }

    public class BlockDto
    {
        public string BlockId { get; set; }

        public int Size { get; set; }
    }
}
