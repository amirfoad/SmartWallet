using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class BaseTransactionalCommand(Guid? sourcePocketId, string trackingId, decimal amount, string? currencyCode = Currency.IRR)
{
    public Guid? SourcePocketId { get; set; } = sourcePocketId;
    public string TrackingId { get; set; } = trackingId;
    public decimal Amount { get; set; } = amount;
    public string? CurrencyCode { get; set; } = currencyCode;
    public Wallet? SourceWallet { get; set; }
    public string? TransactionReferenceId { get; set; }
};