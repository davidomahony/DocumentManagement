using DocumentManagementPOC.Core.Entites;

namespace DocumentManagementPOC.Core.Mocks
{
    public interface ISasService
    {
        MockSas Mint(Guid documentId, Guid uploadId, TimeSpan ttl);
        bool TryResolve(string token, out SasTicket ticket);
    }
}
