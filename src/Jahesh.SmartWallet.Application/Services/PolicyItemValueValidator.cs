using System.Text.Json;
using System.Text.Json.Serialization;
using ErrorOr;
using Jahesh.SmartWallet.Application.Contracts.Services;
using Jahesh.SmartWallet.Application.Models.PolicyModels;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.Application.Services;

public class PolicyItemValueValidator
(IPolicyValidatorStrategy policyValidatorStrategy)
 : IPolicyItemValueValidator
{
    public ErrorOr<Success> ValidateRequestItem(CreatePolicyItemModel item)
    {
        var json = item.PolicyValue is not null
            ? JsonSerializer.Serialize(item.PolicyValue)
            : null;
        if (json is null)
        {
            return Error.Failure(code: PolicyErrors.InvalidPolicyValue, description: "Policy value cannot be null.");
        }
        var policyRule = policyValidatorStrategy.GetPolicyRule(item.PolicyType);
        if (policyRule is null)
        {
            return Error.Failure(code: PolicyErrors.InvalidPolicy, description: $"Policy type '{item.PolicyType}' is not recognized.");
        }
        //policy for deserializing the string based on the type. extra fields are not allowed. null fields are not allowed.
        var deserializeOption = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.Never,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        };
        try
        {
            var deserializedValue = JsonSerializer.Deserialize(json, policyRule.PolicyValueType, deserializeOption);
            if (deserializedValue is null)
            {
                return Error.Failure(code: PolicyErrors.InvalidPolicyValue, description: "Policy value cannot be null.");
            }
            return new Success();
        }
        catch
        {
            return Error.Failure(code: PolicyErrors.InvalidPolicyValue, description: "Policy value is invalid.");
        }
    }

    public ErrorOr<Success> ValidateRequestItems(List<CreatePolicyItemModel> items)
    {
        if (items.Count == 0)
        {
            return Error.Failure(code: PolicyErrors.NoPolicyItems, description: "No policy items provided.");
        }
        var errors = new List<Error>();
        foreach (var item in items)
        {
            var validationResult = ValidateRequestItem(item);
            if (validationResult.IsError)
            {
                errors.AddRange(validationResult.Errors);
            }
        }
        return errors.Count == 0 ? new Success() : errors;
    }
}