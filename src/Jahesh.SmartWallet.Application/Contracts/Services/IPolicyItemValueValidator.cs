using ErrorOr;
using Jahesh.SmartWallet.Application.Models.PolicyModels;

namespace Jahesh.SmartWallet.Application.Contracts.Services;

public interface IPolicyItemValueValidator
{
    ErrorOr<Success> ValidateRequestItem(CreatePolicyItemModel item);

    ErrorOr<Success> ValidateRequestItems(List<CreatePolicyItemModel> items);
}