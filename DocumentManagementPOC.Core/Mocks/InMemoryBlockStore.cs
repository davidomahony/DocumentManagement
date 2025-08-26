using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagementPOC.Core.Mocks
{
    public class InMemoryBlockStore : IUploadBlockRepository
    {
        private readonly InMemoryStore memoryStore;
        public InMemoryBlockStore(InMemoryStore mem) => memoryStore = mem;

        public async Task PutBlockAsync(Guid uploadId, string blockId, Stream content, CancellationToken ct)
        {
            var map = memoryStore.Blocks.GetOrAdd(uploadId, _ => new());
            await using var ms = new MemoryStream();
            await content.CopyToAsync(ms, ct);  // <-- async I/O (allowed)
            map[blockId] = ms.ToArray();        // store the block bytes in memory
        }


        public IReadOnlyList<(string BlockId, int Length)> ListBlocks(Guid uploadId)
        {
            if (!memoryStore.Blocks.TryGetValue(uploadId, out var map)) 
                return Array.Empty<(string, int)>();

            return map.Keys.OrderBy(k => k).Select(k => (k, map[k].Length)).ToList();
        }

        public byte[] Commit(Guid uploadId, IEnumerable<string> orderedBlockIds)
        {
            var map = memoryStore.Blocks.GetOrAdd(uploadId, _ => new());
            var buf = new List<byte>(map.Sum(kv => kv.Value.Length));

            foreach (var id in orderedBlockIds)
            {
                if (!map.TryGetValue(id, out var chunk)) throw new InvalidOperationException($"Missing block {id}");
                buf.AddRange(chunk);
            }

            var committed = buf.ToArray();
            memoryStore.Committed[uploadId] = committed;
            return committed;
        }
    }
}
