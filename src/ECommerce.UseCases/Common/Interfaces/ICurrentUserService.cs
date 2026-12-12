namespace ECommerce.UseCases.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    Guid? BuyerId { get; }
    Guid? GuestId { get;  }
    Guid? SessionId { get; }
}
