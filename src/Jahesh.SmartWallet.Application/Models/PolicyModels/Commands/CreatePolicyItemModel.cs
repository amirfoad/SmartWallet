namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public record CreatePolicyItemModel(string PolicyType, object PolicyValue, int Priority);