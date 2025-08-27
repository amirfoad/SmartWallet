using ErrorOr;
using Jahesh.SmartWallet.Domain.Common;

namespace Jahesh.SmartWallet.Domain.Transaction
{
    public class Transaction : AggregateRoot
    {
        public Guid WalletId { get; private set; }
        public Guid PocketId { get; private set; }
        public Money Money { get; private set; } = null!;
        public Money Balance { get; private set; } = null!;
        public string? ReferenceId { get; private set; }
        public string? TrackingId { get; private set; }
        public string? Description { get; private set; }
        public TransactionType Type { get; private set; }
        public TransactionStatus Status { get; private set; }

        //EF
        private Transaction()
            : base(Guid.NewGuid())
        {
        }

        private Transaction(Guid walletId,
        Guid pocketId,
        Money money,
        Money balance,
         TransactionType type,
         DateTime createdAt,
         TransactionStatus status,
         string referenceId,
         string trackingId,
         string description,
         Guid? id = null)
        : base(id ?? Guid.NewGuid())
        {
            //if (money.Amount <= 0) throw new ArgumentException("Amount must be greater than 0.");
            if (string.IsNullOrEmpty(money.CurrencyCode)) throw new ArgumentException("Currency must be specified.");

            WalletId = walletId;
            PocketId = pocketId;
            Money = money;
            CreatedAt = createdAt;
            Type = type;
            Status = status;
            ReferenceId = referenceId;
            TrackingId = trackingId;
            Balance = balance;
            Description = description;
        }

        public static ErrorOr<Transaction> Create(Guid walletId,
        Guid pocketId,
        Money money,
        Money balance,
        TransactionType type,
         DateTime createdAt,
         TransactionStatus status,
         string referenceId,
         string trackingId,
         string description)
        {
            return new Transaction(walletId, pocketId, money, balance, type, createdAt, status, referenceId, trackingId, description);
        }

        public void Complete()
        {
            Status = TransactionStatus.Completed;
        }

        public void Fail()
        {
            Status = TransactionStatus.Failed;
        }
    }
}