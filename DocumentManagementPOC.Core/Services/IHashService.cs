
namespace DocumentManagementPOC.Core.Services
{
    public interface IHashService
    {
        public string Sha256Hex(ReadOnlySpan<byte> bytes);
    }
}
