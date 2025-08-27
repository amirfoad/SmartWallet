using System.Text.Json;
using ErrorOr;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Microsoft.Extensions.Logging;

namespace Jahesh.SmartWallet.Domain.Services;

public class GroupPermissionValidatorService : IPolicyRule
{
    private readonly ILogger<GroupPermissionValidatorService> _logger;

    public GroupPermissionValidatorService(ILogger<GroupPermissionValidatorService> logger)
    {
        _logger = logger;
    }

    public List<string> PolicyTypes =>
    [
        PolicyType.Deposit,
        PolicyType.Withdraw,
        PolicyType.TransferIn,
        PolicyType.TransferOut,
        PolicyType.PurchaseIn,
        PolicyType.PurchaseOut,
        PolicyType.Settlement
    ];

    public Type PolicyValueType => typeof(ObjectPermissionModel);

    public async Task<ErrorOr<Success>> ValidateAsync(PolicyValidationContext policyContext,
        PolicyItem policyItem, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(policyItem.PolicyValueJson))
            return ErrorOr<Success>.From([Error.Failure(code: PolicyErrors.InvalidPolicy)]);

        try
        {
            var policyValue = JsonSerializer.Deserialize<ObjectPermissionModel>(policyItem.PolicyValueJson);
            return policyValue.IsAllowed ? new Success() : Error.Failure(code: PolicyErrors.DisAllowedTransactionType);
        }
        catch (Exception e)
        {
            _logger.LogError(e, e.Message);
            return ErrorOr<Success>.From([Error.Failure(code: PolicyErrors.InvalidPolicy)]);
        }
    }

    public struct ObjectPermissionModel(bool isAllowed)
    {
        public bool IsAllowed { get; init; } = isAllowed;
    }
}