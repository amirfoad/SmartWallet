namespace Jahesh.SmartWallet.Domain.Common;

public static class Currency
{
    public const string IRR = "IRR";
    public const string USD = "USD";

    public static bool ValidateCurrency(string currencyCode)
    {
        var validCurrencies = new List<string> { IRR, USD };
        return validCurrencies.Contains(currencyCode);
    }
}