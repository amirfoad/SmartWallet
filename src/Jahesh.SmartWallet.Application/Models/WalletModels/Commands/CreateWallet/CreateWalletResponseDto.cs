using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public record CreateWalletResponseDto(Guid WalletId)
{
    public static explicit operator CreateWalletResponseDto(Wallet entity) => new CreateWalletResponseDto(entity.Id);
};