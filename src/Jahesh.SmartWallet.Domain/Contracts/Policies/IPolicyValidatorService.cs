using ErrorOr;
using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.Domain.Contracts;

public interface IPolicyValidatorService
{
    Task<ErrorOr<Success>> ValidateAsync(PolicyValidationContext policyContext,
        CancellationToken cancellationToken);
}