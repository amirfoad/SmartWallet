namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public struct CreatePocketRequestDto
{
    public CreatePocketRequestDto()
    {
    }

    public Guid PolicyId { get; set; }
    public string PocketName { get; set; } = string.Empty;
    public decimal? InitialBalance { get; set; } = decimal.Zero;
}