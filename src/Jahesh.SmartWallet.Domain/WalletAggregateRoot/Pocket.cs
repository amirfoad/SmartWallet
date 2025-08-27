using ErrorOr;
using Jahesh.SmartWallet.Domain.Common;

namespace Jahesh.SmartWallet.Domain.WalletAggregateRoot
{
    public class Pocket : Entity
    {
        public Money Balance { get; private set; } = Money.Zero().Value;
        public string Name { get; private set; }
        public Guid PolicyId { get; set; }
        public bool IsDefault { get; set; }

        private Pocket()
        : base(Guid.NewGuid())
        {
        }

        protected Pocket(Money balance, string name, Guid policyId, Guid? id, bool isDefault) : base(id ?? Guid.NewGuid())
        {
            Balance = balance;
            Name = name;
            PolicyId = policyId;
            IsDefault = isDefault;
        }

        public static ErrorOr<Pocket> Create(string name,
            Guid policyId,
            bool isDefault,
            Money? initialBalance = null,
            Guid? id = null)
        {
            var balance = initialBalance ?? Money.Zero();
            if (balance.IsError)
                return Error.Failure(code: PocketErrors.CreationFailure,
                    description: "Failed to create a pocket with zero balance.");

            return new Pocket(balance.Value, name, policyId, id ?? Guid.NewGuid(), isDefault);
        }

        public ErrorOr<Success> Deposit(Money money)
        {
            if (money.Amount <= 0)
                return Error.Validation(code: PocketErrors.InsufficientFunds
                , description: "Amount must be greater than 0.");

            if (money.CurrencyCode != Balance.CurrencyCode)
                return Error.Validation(code: PocketErrors.CurrencyMismatch
                , description: "Currency mismatch.");
            Balance += money;
            return Result.Success;
        }

        public ErrorOr<Success> Withdraw(Money money)
        {
            if (money.Amount <= 0)
                return Error.Validation(code: PocketErrors.InvalidAmount
                , description: "Amount must be greater than 0.");
            if (money.CurrencyCode != Balance.CurrencyCode)
                return Error.Validation(code: PocketErrors.CurrencyMismatch
                , description: "Currency mismatch.");
            if (Balance.Amount < money.Amount)
                return Error.Validation(code: PocketErrors.InsufficientFunds
                , description: "Insufficient funds.");
            Balance -= money;
            return Result.Success;
        }
    }
}