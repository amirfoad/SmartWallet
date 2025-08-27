using Jahesh.SmartWallet.Application.Contracts.Handlers;
using Jahesh.SmartWallet.Application.Models.Chains;

namespace Jahesh.SmartWallet.Application.Services.ChainHandlers;

public abstract class ChainHandlerBase : IChainHandler
{
    private IChainHandler? _next;

    public IChainHandler SetNext(IChainHandler next)
    {
        _next = next;
        return next;
    }

    public async Task HandleAsync(object context, CancellationToken ct)
    {
        var contextBaseType = context as BaseChainContext;
        if (!contextBaseType!.IsValid)
            return;

        await ProcessAsync(context, ct);

        if (_next != null)
            await _next.HandleAsync(context, ct);
    }

    protected abstract Task ProcessAsync(object context, CancellationToken ct);
}