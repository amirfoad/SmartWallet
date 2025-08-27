using Jahesh.SmartWallet.Application.Models.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public record WalletGetBalanceQuery(Guid WalletId, Guid? PocketId) :
    IRequest<ServiceQueryResult<WalletBalanceResponseDto?>>;