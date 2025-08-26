namespace DocumentManagementPOC.Core.Mocks
{
    public interface IUploadBlockRepository
    {
        Task PutBlockAsync(Guid uploadId, string blockId, Stream content, CancellationToken ct);

        IReadOnlyList<(string BlockId, int Length)> ListBlocks(Guid uploadId);

        byte[] Commit(Guid uploadId, IEnumerable<string> orderedBlockIds);
    }
}
