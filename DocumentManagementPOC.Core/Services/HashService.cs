using System.Security.Cryptography;
using System.Text;

namespace DocumentManagementPOC.Core.Services
{
    public class HashService : IHashService
    {
        public string Sha256Hex(ReadOnlySpan<byte> bytes)
        {
            var hash = SHA256.HashData(bytes);
            var sb = new StringBuilder(hash.Length * 2);
            foreach (var b in hash) sb.Append(b.ToString("X2"));
            return sb.ToString();
        }
    }
}
