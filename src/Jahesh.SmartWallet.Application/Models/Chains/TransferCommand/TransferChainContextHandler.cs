using Jahesh.SmartWallet.Application.Handlers;
using Jahesh.SmartWallet.Application.Models.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.Chains;

public class TransferChainContextHandler :
IRequestHandler<TransferChainContext, ServiceCommandResult<WalletTransferResponseDto?>>
{
    public TransferChainContextHandler(
        TransactionHandler transactionHandler,
        PolicyHandler policyHandler,
        WalletTrackingIdHandler trackingIdHandler,
        TransactionIdChainHandler transactionIdHandler,
        SourceWalletExistsChainHandler sourceWalletExistsChainHandler,
        TransferDestinationPolicyHandler destinationPolicyHandler,
        DestinationWalletExistsChainHandler destinationWalletExistsChainHandler)
    {
        _transactionHandler = transactionHandler;
        _policyHandler = policyHandler;
        _trackingIdHandler = trackingIdHandler;
        _transactionIdHandler = transactionIdHandler;
        _sourceWalletExistsChainHandler = sourceWalletExistsChainHandler;
        _destinationPolicyHandler = destinationPolicyHandler;
        _destinationWalletExistsChainHandler = destinationWalletExistsChainHandler;
    }

    private readonly TransactionHandler _transactionHandler;
    private readonly PolicyHandler _policyHandler;
    private readonly WalletTrackingIdHandler _trackingIdHandler;
    private readonly TransactionIdChainHandler _transactionIdHandler;
    private readonly SourceWalletExistsChainHandler _sourceWalletExistsChainHandler;
    private readonly TransferDestinationPolicyHandler _destinationPolicyHandler;
    private readonly DestinationWalletExistsChainHandler _destinationWalletExistsChainHandler;

    public async ValueTask<ServiceCommandResult<WalletTransferResponseDto?>> Handle(TransferChainContext request, CancellationToken cancellationToken)
    {
        _trackingIdHandler
            .SetNext(_transactionIdHandler)
            .SetNext(_sourceWalletExistsChainHandler)
            .SetNext(_destinationWalletExistsChainHandler)
            .SetNext(_policyHandler)
            .SetNext(_destinationPolicyHandler)
            .SetNext(_transactionHandler);

        await _trackingIdHandler.HandleAsync(request, cancellationToken);

        return ServiceCommandResult<WalletTransferResponseDto?>.FromObject(request.Response!);
    }
}