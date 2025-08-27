namespace Jahesh.SmartWallet.Application.Contracts.Handlers;

public interface IChainHandler
{
    IChainHandler SetNext(IChainHandler next);

    Task HandleAsync(object context, CancellationToken ct);
}