using Jahesh.SmartWallet.Domain.Common;

namespace Jahesh.SmartWallet.Application.Models.CreateWallet;

public readonly struct CreateWalletRequestModel
{
    public CreateWalletRequestModel(string userUniqueId, Guid policyId, string? currencyCode = Currency.IRR)
    {
        UserUniqueId = userUniqueId;
        PolicyId = policyId;
        CurrencyCode = currencyCode;
    }

    public string UserUniqueId { get; init; }
    public Guid PolicyId { get; init; }
    public string? CurrencyCode { get; init; }
}