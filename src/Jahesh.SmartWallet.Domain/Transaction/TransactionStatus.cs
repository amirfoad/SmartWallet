using System.Text.Json.Serialization;

namespace Jahesh.SmartWallet.Domain.Transaction
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TransactionStatus
    {
        Pending,
        Completed,
        Failed
    }
}