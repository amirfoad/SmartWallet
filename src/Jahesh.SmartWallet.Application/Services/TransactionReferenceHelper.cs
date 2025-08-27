namespace Jahesh.SmartWallet.Application.Services;

public static class TransactionReferenceHelper
{
    public static string GenerateTransactionReferenceId(Guid walletId, Guid? pocketId = null)
    {
        var randomNumber = Random.Shared.Next(1000, 9999);
        var currentTime = DateTimeOffset.UtcNow.Microsecond;
        var pocketIdPart = pocketId.HasValue ? $"{pocketId.Value.ToString().Split("_")[0]}_" : string.Empty;
        return $"{currentTime}_{walletId.ToString().Split("_")[0]}_{pocketIdPart}{randomNumber}";
    }
}