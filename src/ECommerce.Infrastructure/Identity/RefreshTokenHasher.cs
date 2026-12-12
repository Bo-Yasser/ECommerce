using ECommerce.UseCases.Common.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Infrastructure.Identity;
public sealed class RefreshTokenHasher : IRefreshTokenHasher
{
    public string Hash(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }
}
