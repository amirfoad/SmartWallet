using ErrorOr;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.DomainEvents;
using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Domain.WalletAggregateRoot;

public class Wallet : AggregateRoot
{
    public List<Pocket> Pockets { get; set; } = new List<Pocket>();
    private string? _currencyCode = Currency.IRR;
    public string CurrencyCode => _currencyCode ?? Currency.IRR;
    public string UserUniqueId { get; set; } = null!;
    public string OwnerId { get; set; } = null!;

    private Wallet()
    : base(Guid.NewGuid())
    {
        //ef
    }

    private Wallet(string userUniqueId,
        string ownerId,
        string currencyCode,
        Guid? id = null)
    : base(id)
    {
        _currencyCode = currencyCode;
        UserUniqueId = userUniqueId;
        OwnerId = ownerId;
        Pockets = [];
    }

    public static ErrorOr<Wallet> Create(string userUniqueId,
        string ownerId,
        Guid policyId,
        string? currencyCode = Currency.IRR,
        Guid? id = null,
        Guid? defaultPocketId = null)
    {
        if (!Currency.ValidateCurrency(currencyCode ?? String.Empty))
            return ErrorOr<Wallet>.From([Error.Validation(code: WalletErrors.InvalidCurrency,
                description: "Invalid currency code")]);

        if (string.IsNullOrEmpty(userUniqueId) || string.IsNullOrEmpty(ownerId))
            return ErrorOr<Wallet>.From([Error.Validation(code: WalletErrors.InvalidUniqueIdOrOwnerId,
                description: "Invalid UniqueId or OwnerId")]);

        var wallet = new Wallet(
            userUniqueId,
            ownerId,
            currencyCode!,
            id ?? Guid.NewGuid());
        var pocket = wallet.CreateDefaultPocket(policyId, defaultPocketId);
        if (pocket.IsError)
            return pocket.Errors;

        wallet.AddEvent(WalletTransactionEvent.Create(wallet.Id,
            pocket.Value.Id,
            0,
            currencyCode!,
            pocket.Value.Balance,
            TransactionType.ReConciliation,
            wallet.CreatedAt,
            TransactionStatus.Completed,
            "Wallet creation",
            "Wallet creation",
            "Wallet creation"));
        return wallet;
    }

    public ErrorOr<Money> GetBalance(Guid? pocketId = null)
    {
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        return pocket.Balance;
    }

    public ErrorOr<Money> GetTotalBalance()
    {
        var result = Money.Zero().Value;
        Pockets.ForEach(x => result += x.Balance);
        return result;
    }

    public ErrorOr<Success> Deposit(Money money, string referenceId, string description, string trackingId, Guid? pocketId = null)
    {
        var createdAt = DateTime.UtcNow;
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var depositResult = pocket.Deposit(money);
        if (depositResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.Deposit,
                createdAt,
                TransactionStatus.Failed,
                description,
                referenceId,
                trackingId));
            return depositResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.Deposit,
                createdAt,
                TransactionStatus.Completed,
                description,
                referenceId,
                trackingId));
        return Result.Success;
    }

    public ErrorOr<Success> Withdraw(Money money, string referenceId, string description, string trackingId, Guid? pocketId = null)
    {
        var createdAt = DateTime.UtcNow;
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var depositResult = pocket.Withdraw(money);
        if (depositResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.Withdrawal,
                createdAt,
                TransactionStatus.Failed,
                description, referenceId, trackingId));
            return depositResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
            pocket.Id,
            money.Amount,
            money.CurrencyCode,
            pocket.Balance,
            TransactionType.Withdrawal,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        return Result.Success;
    }

    public ErrorOr<Success> Transfer(Money money, string referenceId, string description, string trackingId, Guid? fromPocketId = null, Guid? toPocketId = null)
    {
        var createdAt = DateTime.UtcNow;
        if (fromPocketId == null || toPocketId == null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var fromPocket = GetPocket(fromPocketId.Value);
        var toPocket = GetPocket(toPocketId.Value);
        if (fromPocket is null || toPocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var withdrawResult = fromPocket.Withdraw(money);
        if (withdrawResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                fromPocket.Id,
                money.Amount,
                money.CurrencyCode,
                fromPocket.Balance,
                TransactionType.Withdrawal,
                createdAt,
                TransactionStatus.Failed,
                description, referenceId, trackingId));
            return withdrawResult.Errors;
        }
        var depositResult = toPocket.Deposit(money);
        if (depositResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                toPocket.Id,
                money.Amount,
                money.CurrencyCode,
                toPocket.Balance,
                TransactionType.Deposit,
                createdAt,
                TransactionStatus.Failed,
                description,
                referenceId,
                trackingId));
            return depositResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
            fromPocket.Id,
            money.Amount,
            money.CurrencyCode,
            fromPocket.Balance,
            TransactionType.Withdrawal,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        AddEvent(WalletTransactionEvent.Create(Id,
            toPocket.Id,
            money.Amount,
            money.CurrencyCode,
            toPocket.Balance,
            TransactionType.Deposit,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        return Result.Success;
    }

    public ErrorOr<Success> TransferOut(Money money, string referenceId, string description, string trackingId, Guid? pocketId = null)
    {
        var createdAt = DateTime.UtcNow;
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var withdrawResult = pocket.Withdraw(money);
        if (withdrawResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.TransferOut,
                createdAt,
                TransactionStatus.Failed,
                description,
                referenceId,
                trackingId));
            return withdrawResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
            pocket.Id,
            money.Amount,
            money.CurrencyCode,
            pocket.Balance,
            TransactionType.TransferOut,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        return Result.Success;
    }

    public ErrorOr<Success> RevertTransferOut(Money money, string referenceId, string description, string trackingId, Guid? pocketId)
    {
        var createdAt = DateTime.UtcNow;
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var withdrawResult = pocket.Deposit(money);
        if (withdrawResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.RevertTransferOut,
                createdAt,
                TransactionStatus.Failed,
                description,
                referenceId,
                trackingId));
            return withdrawResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
            pocket.Id,
            money.Amount,
            money.CurrencyCode,
            pocket.Balance,
            TransactionType.RevertTransferOut,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        return Result.Success;
    }

    public ErrorOr<Success> TransferIn(Money money, string referenceId, string description, string trackingId, Guid? pocketId = null)
    {
        var createdAt = DateTime.UtcNow;
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var depositResult = pocket.Deposit(money);
        if (depositResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.TransferIn,
                createdAt,
                TransactionStatus.Failed,
                description,
                referenceId,
                trackingId));
            return depositResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
            pocket.Id,
            money.Amount,
            money.CurrencyCode,
            pocket.Balance,
            TransactionType.TransferIn,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        return Result.Success;
    }

    public ErrorOr<Success> PurchaseOut(Money money, string referenceId, string description, string trackingId, Guid? pocketId = null)
    {
        var createdAt = DateTime.UtcNow;
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var withdrawResult = pocket.Withdraw(money);
        if (withdrawResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.PurchaseOut,
                createdAt,
                TransactionStatus.Failed,
                description,
                referenceId,
                trackingId));
            return withdrawResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
            pocket.Id,
            money.Amount,
            money.CurrencyCode,
            pocket.Balance,
            TransactionType.PurchaseOut,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        return Result.Success;
    }

    public ErrorOr<Success> PurchaseIn(Money money, string referenceId, string description, string trackingId, Guid? pocketId = null)
    {
        var createdAt = DateTime.UtcNow;
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var depositResult = pocket.Deposit(money);
        if (depositResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.PurchaseIn,
                createdAt,
                TransactionStatus.Failed,
                description,
                referenceId,
                trackingId));
            return depositResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
            pocket.Id,
            money.Amount,
            money.CurrencyCode,
            pocket.Balance,
            TransactionType.PurchaseIn,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        return Result.Success;
    }

    public ErrorOr<Success> RevertPurchaseOut(Money money, string referenceId, string description, string trackingId, Guid? pocketId)
    {
        var createdAt = DateTime.UtcNow;
        var pocket = pocketId == null ? GetDefaultPocket() : GetPocket(pocketId.Value);
        if (pocket is null)
        {
            return Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found");
        }
        var withdrawResult = pocket.Deposit(money);
        if (withdrawResult.IsError)
        {
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Id,
                money.Amount,
                money.CurrencyCode,
                pocket.Balance,
                TransactionType.RevertPurchaseOut,
                createdAt,
                TransactionStatus.Failed,
                description,
                referenceId,
                trackingId));
            return withdrawResult.Errors;
        }
        AddEvent(WalletTransactionEvent.Create(Id,
            pocket.Id,
            money.Amount,
            money.CurrencyCode,
            pocket.Balance,
            TransactionType.RevertPurchaseOut,
            createdAt,
            TransactionStatus.Completed,
            description,
            referenceId,
            trackingId));
        return Result.Success;
    }

    public IReadOnlyList<Pocket> GetPockets() => Pockets.AsReadOnly();

    public Pocket? GetPocket(Guid? pocketId = null)
    {
        return
            pocketId == null ? GetDefaultPocket() : Pockets.FirstOrDefault(p => p.Id == pocketId);
    }

    public Pocket? GetDefaultPocket()
    {
        return Pockets.FirstOrDefault(x => x.IsDefault);
    }

    public ErrorOr<Pocket> CreatePocket(Guid policyId, string pocketName, decimal? initialBalance = decimal.Zero, Guid? pocketId = null)
    {
        if (string.IsNullOrEmpty(pocketName))
            return Error.Validation(code: PocketErrors.InvalidPocketName, description: "Pocket name cannot be empty.");

        if (Pockets.Any(p => p.Name == pocketName || p.PolicyId == policyId))
            return Error.Validation(code: PocketErrors.Duplicate, description: "Pocket with this name or policy already exists for this wallet.");
        var initialMoney = initialBalance == null ? Money.Zero() : Money.Create(initialBalance.Value, CurrencyCode);
        if (initialMoney.IsError)
            return initialMoney.Errors;

        var pocket = Pocket.Create(pocketName, policyId, false, initialMoney.Value, pocketId);
        if (pocket.IsError)
            return pocket.Errors;

        AddEvent(WalletTransactionEvent.Create(Id,
            pocket.Value.Id,
            0,
            CurrencyCode!,
            Money.Zero().Value,
            TransactionType.ReConciliation,
            pocket.Value.CreatedAt,
            TransactionStatus.Completed,
            "Pocket creation",
            "Pocket creation",
            "Pocket creation"));
        if (initialBalance > 0)
            AddEvent(WalletTransactionEvent.Create(Id,
                pocket.Value.Id,
                initialBalance.Value,
                CurrencyCode!,
                pocket.Value.Balance,
                TransactionType.Deposit,
                pocket.Value.CreatedAt,
                TransactionStatus.Completed,
                "Pocket initial balance",
                "Pocket initial balance",
                "Pocket initial balance"));

        Pockets.Add(pocket.Value);
        return pocket;
    }

    private ErrorOr<Pocket> CreateDefaultPocket(Guid policyId, Guid? defaultPocketId = null)
    {
        //todo: check if pocket rule is null create with default rule
        var pocket = Pocket.Create("جیب پیشفرض", policyId, true, Money.Zero().Value, defaultPocketId);
        Pockets.Add(pocket.Value);
        return pocket;
    }
}