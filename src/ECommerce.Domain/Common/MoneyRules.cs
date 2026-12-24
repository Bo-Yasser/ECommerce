namespace ECommerce.Domain.Common;

public static class MoneyRules
{
    public const int Precision = 18;
    public const int Scale = 2;

    public static bool HasValidScale(decimal amount)
    {
        return decimal.Round(amount, Scale) == amount;
    }
}