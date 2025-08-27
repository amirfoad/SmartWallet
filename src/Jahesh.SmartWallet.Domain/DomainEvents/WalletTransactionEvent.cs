using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Common.Exceptions;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Domain.DomainEvents;

public class WalletTransactionEvent
: IDomainEvent
{
    public Guid WalletId { get; }
    public Guid PocketId { get; }
    public Money Money { get; }
    public Money Balance { get; }
    public string Description { get; }
    public string ReferenceId { get; }
    public string TrackingId { get; }
    public DateTime CreatedAt { get; }
    public TransactionType Type { get; }
    public TransactionStatus Status { get; }

    public WalletTransactionEvent
    (Guid walletId,
    Guid pocketId,
    decimal amount,
     string currency,
    Money balance,
    string description,
    string referenceId,
    string trackingId,
    TransactionType type,
    DateTime createdAt,
    TransactionStatus status)
    {
        var moneyResult = Money.Create(amount, currency);
        if (moneyResult.IsError) throw new MoneyExceptions(moneyResult);

        Money = moneyResult.Value;
        WalletId = walletId;
        PocketId = pocketId;
        Description = description;
        ReferenceId = referenceId;
        TrackingId = trackingId;
        Type = type;
        CreatedAt = createdAt;
        Status = status;
        Balance = balance;
    }

    public static WalletTransactionEvent Create(Guid walletId,
    Guid pocketId,
    decimal amount,
    string currency,
    Money balance,
    TransactionType type,
    DateTime createdAt,
    TransactionStatus status,
    string description,
    string referenceId,
    string trackingId) =>
    new(walletId, pocketId, amount, currency, balance, description, referenceId, trackingId, type, createdAt, status);
}