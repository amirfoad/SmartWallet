using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Services.ChainHandlers;
using Mediator;

namespace Jahesh.SmartWallet.Application.Handlers;

public class TransactionHandler
: ChainHandlerBase
{
    private readonly IMediator _mediator;

    public TransactionHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    protected override async Task ProcessAsync(object context, CancellationToken ct)
    {
        var transactionContext = context as BaseChainContext;
        var response = await _mediator.Send(transactionContext!.Command!, ct);
        transactionContext.Response = response!;
    }
}