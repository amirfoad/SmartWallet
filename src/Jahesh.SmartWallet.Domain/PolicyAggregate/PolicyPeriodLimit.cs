using System.Text.Json.Serialization;

namespace Jahesh.SmartWallet.Domain.PolicyAggregate;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PolicyPeriodLimit
{
    Daily = 0,
    Hourly = 1,
    Monthly = 2,
    Weakly = 3,
    CurrentValue = 4
}