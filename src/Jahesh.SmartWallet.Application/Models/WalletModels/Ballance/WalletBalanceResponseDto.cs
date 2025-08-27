using Jahesh.SmartWallet.Domain.Common;

namespace Jahesh.SmartWallet.Application.Models;

public record WalletBalanceResponseDto
{
    public decimal Balance { get; }
    public string CurrencyCode { get; }

    public WalletBalanceResponseDto(decimal balance, string currencyCode)
    {
        Balance = balance;
        CurrencyCode = currencyCode;
    }

    public static explicit operator WalletBalanceResponseDto(Money entity) => new(entity.Amount,
            entity.CurrencyCode);
}