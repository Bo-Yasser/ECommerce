namespace ECommerce.UseCases.Common.Interfaces;
public interface IOtpProtector
{
    string Protect(string purpose, string email, string code);

    bool Verify(
        string purpose,
        string email,
        string code,
        string protectedCode);
}
