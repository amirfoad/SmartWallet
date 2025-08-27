namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public struct UpdatePolicyDto
{
    public UpdatePolicyDto()
    {
    }

    public string Name { get; set; }
    public string Description { get; set; }
    public List<PolicyItemDto> PolicyItems { get; set; }
}