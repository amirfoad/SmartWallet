using Jahesh.SmartWallet.Application.Models.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public record CreatePocketCommand(Guid WalletId, Guid PolicyId, string PocketName, decimal? InitialBalance = decimal.Zero)
    : IRequest<ServiceCommandResult<CreatePocketResponseDto?>>;