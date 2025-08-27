using Jahesh.SmartWallet.Application.Handlers;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels.Purchase;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.Chains;

public class PurchaseChainContextHandler :
IRequestHandler<PurchaseChainContext, ServiceCommandResult<WalletPurchaseResponseDto?>>
{
    public PurchaseChainContextHandler(
        TransactionHandler transactionHandler,
        PolicyHandler policyHandler,
        WalletTrackingIdHandler trackingIdHandler,
        TransactionIdChainHandler transactionIdHandler,
        SourceWalletExistsChainHandler sourceWalletExistsChainHandler,
        PurchaseInWalletExistsChainHandler purchaseInWalletExistsChainHandler)
    {
        _transactionHandler = transactionHandler;
        _policyHandler = policyHandler;
        _trackingIdHandler = trackingIdHandler;
        _transactionIdHandler = transactionIdHandler;
        _sourceWalletExistsChainHandler = sourceWalletExistsChainHandler;
        _purchaseInWalletExistsChainHandler = purchaseInWalletExistsChainHandler;
    }

    private readonly TransactionHandler _transactionHandler;
    private readonly PolicyHandler _policyHandler;
    private readonly WalletTrackingIdHandler _trackingIdHandler;
    private readonly TransactionIdChainHandler _transactionIdHandler;
    private readonly SourceWalletExistsChainHandler _sourceWalletExistsChainHandler;
    private readonly PurchaseInWalletExistsChainHandler _purchaseInWalletExistsChainHandler;

    public async ValueTask<ServiceCommandResult<WalletPurchaseResponseDto?>> Handle(PurchaseChainContext request, CancellationToken cancellationToken)
    {
        _trackingIdHandler
            .SetNext(_transactionIdHandler)
            .SetNext(_sourceWalletExistsChainHandler)
            .SetNext(_purchaseInWalletExistsChainHandler)
            .SetNext(_policyHandler)
            .SetNext(_transactionHandler);

        await _trackingIdHandler.HandleAsync(request, cancellationToken);

        return ServiceCommandResult<WalletPurchaseResponseDto?>.FromObject(request.Response!);
    }
}