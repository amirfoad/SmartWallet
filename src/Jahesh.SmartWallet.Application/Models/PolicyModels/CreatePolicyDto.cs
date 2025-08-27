namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public struct CreatePolicyDto
{
    public CreatePolicyDto()
    {
    }

    public string Name { get; set; }
    public string Description { get; set; }
    public List<PolicyItemDto> PolicyItems { get; set; }
}