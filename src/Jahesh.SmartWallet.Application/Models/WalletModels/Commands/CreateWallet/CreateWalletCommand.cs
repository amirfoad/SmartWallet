using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;
public record CreateWalletCommand(string UserUniqueId, string? OwnerId, Guid PolicyId, string? CurrencyCode = Currency.IRR)
    : IRequest<ServiceCommandResult<CreateWalletResponseDto?>>;