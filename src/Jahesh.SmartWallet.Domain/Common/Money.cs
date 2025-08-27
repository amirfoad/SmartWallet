using ErrorOr;
using Jahesh.SmartWallet.Domain.Common.CommonErrors;

namespace Jahesh.SmartWallet.Domain.Common;

public class Money : ValueObject
{
    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; } = Currency.IRR;

    private Money()
    {
        //EF
    }

    protected Money(decimal amount, string currencyCode)
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative.");
        Amount = amount;
        CurrencyCode = currencyCode ?? throw new ArgumentException("Currency cannot be null.");
    }

    public static ErrorOr<Money> Create(decimal amount, string currencyCode)
    {
        if (amount < 0)
            return Error.Validation(code: MoneyErrors.InvalidAmount, description: "Amount cannot be negative.");
        if (string.IsNullOrEmpty(currencyCode))
            return Error.Validation(code: MoneyErrors.InvalidCurrency, description: "Currency cannot be null.");
        if (!Currency.ValidateCurrency(currencyCode))
            return Error.Validation(code: MoneyErrors.InvalidCurrency, description: "Invalid currency code.");
        return new Money(amount, currencyCode);
    }

    public static ErrorOr<Money> Zero(string? currencyCode = Currency.IRR)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return Error.Validation(code: MoneyErrors.InvalidCurrency, description: "Currency cannot be null.");
        if (!Currency.ValidateCurrency(currencyCode))
            return Error.Validation(code: MoneyErrors.InvalidCurrency, description: "Invalid currency code.");
        return new Money(decimal.Zero, currencyCode);
    }

    public static Money operator +(Money m1, Money m2)
    {
        if (m1.CurrencyCode != m2.CurrencyCode)
            throw new InvalidOperationException("Currencies must be the same.");

        return new Money(m1.Amount + m2.Amount, m1.CurrencyCode);
    }

    public static Money operator -(Money m1, Money m2)
    {
        if (m1.CurrencyCode != m2.CurrencyCode)
            throw new InvalidOperationException("Currencies must be the same.");

        if (m1.Amount < m2.Amount)
            throw new InvalidOperationException("Insufficient funds.");

        return new Money(m1.Amount - m2.Amount, m1.CurrencyCode);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return CurrencyCode;
    }
}