
using ECommerce.UseCases.Common.Interfaces;
using System.Security.Cryptography;

namespace ECommerce.Infrastructure.Security;

public sealed class NumericOtpGenerator : IOtpGenerator
{
    public string GenerateCode(int length)
    {
        if (length is < 4 or > 10)
            throw new ArgumentOutOfRangeException(nameof(length));

        var characters = new char[length];

        for (var i = 0; i < characters.Length; i++)
        {
            characters[i] = (char)('0' + RandomNumberGenerator.GetInt32(0, 10));
        }

        return new string(characters);
    }
}
