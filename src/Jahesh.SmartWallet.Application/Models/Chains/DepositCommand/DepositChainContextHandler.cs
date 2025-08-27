using Jahesh.SmartWallet.Application.Handlers;
using Jahesh.SmartWallet.Application.Models.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.Chains;

public class DepositChainContextHandler :
 IRequestHandler<DepositChainContext, ServiceCommandResult<WalletDepositResponseDto?>>
{
    private readonly TransactionHandler _transactionHandler;
    private readonly PolicyHandler _policyHandler;
    private readonly WalletTrackingIdHandler _trackingIdHandler;
    private readonly TransactionIdChainHandler _transactionIdHandler;
    private readonly SourceWalletExistsChainHandler _sourceWalletExistsChainHandler;

    public DepositChainContextHandler(TransactionHandler transactionHandler,
        PolicyHandler policyHandler,
        WalletTrackingIdHandler trackingIdHandler,
        TransactionIdChainHandler transactionIdHandler,
        SourceWalletExistsChainHandler sourceWalletExistsChainHandler)
    {
        _transactionHandler = transactionHandler;
        _policyHandler = policyHandler;
        _trackingIdHandler = trackingIdHandler;
        _transactionIdHandler = transactionIdHandler;
        _sourceWalletExistsChainHandler = sourceWalletExistsChainHandler;
    }

    public async ValueTask<ServiceCommandResult<WalletDepositResponseDto?>> Handle(DepositChainContext request, CancellationToken cancellationToken)
    {
        _trackingIdHandler
            .SetNext(_transactionIdHandler)
            .SetNext(_sourceWalletExistsChainHandler)
            .SetNext(_policyHandler)
            .SetNext(_transactionHandler);

        await _trackingIdHandler.HandleAsync(request, cancellationToken);

        return ServiceCommandResult<WalletDepositResponseDto?>.FromObject(request.Response!);
    }
}