using Jahesh.SmartWallet.Application.Models.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public record GetWalletQuery(Guid WalletId) :
    IRequest<ServiceQueryResult<WalletDto?>>;