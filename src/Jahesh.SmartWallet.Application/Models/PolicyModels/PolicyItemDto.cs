using System.Text.Json;
using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public record PolicyItemDto(string PolicyType, object PolicyValue, int Priority)
{
    public static explicit operator PolicyItemDto(PolicyItem item) =>
        new(item.PolicyType, item.PolicyValueJson != null ? JsonSerializer.Deserialize<object>(item.PolicyValueJson) ?? "" : "", item.Priority);
};