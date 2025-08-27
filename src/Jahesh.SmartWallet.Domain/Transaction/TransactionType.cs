using System.Text.Json.Serialization;

namespace Jahesh.SmartWallet.Domain.Transaction
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer,
        TransferIn,
        TransferOut,
        Purchase,
        PurchaseIn,
        PurchaseOut,
        RevertPurchaseOut,
        RevertTransferOut,
        ReConciliation
    }
}