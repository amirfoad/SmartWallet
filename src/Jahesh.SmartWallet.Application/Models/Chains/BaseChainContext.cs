using Jahesh.SmartWallet.Domain.Transaction;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Application.Models.Chains;

public abstract class BaseChainContext
{
    private Guid? _sourcePocketId;

    protected BaseChainContext(TransactionType sourceTransactionType,
    object command,
    Type commandType,
    Guid sourceWalletId)
    {
        SourceTransactionType = sourceTransactionType;
        Command = command;
        CommandType = commandType;
        SourceWalletId = sourceWalletId;
    }

    public TransactionType SourceTransactionType { get; }
    public Guid SourceWalletId { get; }
    public bool IsValid { get; set; } = true;
    public string? TransactionReferenceId { get; set; }
    public Wallet? SourceWallet { get; set; }

    public Guid? SourcePocketId
    {
        get
        {
            if (_sourcePocketId.HasValue) return _sourcePocketId.Value;
            if (SourceWallet is not null)
            {
                var pocket = SourceWallet.GetDefaultPocket();
                if (pocket is not null)
                    _sourcePocketId = pocket.Id;
            }
            return _sourcePocketId;
        }
    }

    public object? Response { get; set; }
    public object Command { get; set; }
    public Type CommandType { get; set; }
}