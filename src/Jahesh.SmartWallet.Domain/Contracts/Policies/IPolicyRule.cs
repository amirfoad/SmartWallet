using ErrorOr;
using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.Domain.Contracts;

public interface IPolicyRule
{
    List<string> PolicyTypes { get; }

    /// <summary>
    /// Determines the type of the policy value for converting to json.
    /// </summary>
    Type PolicyValueType { get; }

    Task<ErrorOr<Success>> ValidateAsync(PolicyValidationContext policyContext, PolicyItem policyItem,
        CancellationToken cancellationToken);
}