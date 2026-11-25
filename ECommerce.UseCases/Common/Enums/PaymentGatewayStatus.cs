namespace ECommerce.UseCases.Common.Enums;
public enum PaymentGatewayStatus
{
    Pending = 1,
    RequiresCustomerAction = 2,
    Processing = 3,
    Succeeded = 4,
    Failed = 5,
    Cancelled = 6,
    Unknown = 7
}

