namespace ECommerce.UseCases.Common.Interfaces;
public interface IRefreshTokenHasher
{
    string Hash(string token);
}