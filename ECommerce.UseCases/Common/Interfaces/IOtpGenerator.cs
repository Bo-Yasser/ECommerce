namespace ECommerce.UseCases.Common.Interfaces;
public interface IOtpGenerator
{
    string GenerateCode(int length);
}