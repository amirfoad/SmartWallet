using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Jahesh.SmartWallet.Domain.Services;
using Jahesh.SmartWallet.UnitTests.Helper;

namespace Jahesh.SmartWallet.UnitTests;

public class PolicyTests
{
    [Fact]
    public void Policy_WhenCreate_ShouldHaveValidId()
    {
        //Arrange & Act
        var policy = PolicyFactory.CreatePolicy();

        //Assert
        policy.Id.Should().NotBe(Guid.Empty);
    }

    /// <summary>
    /// policy must have all policy types
    /// </summary>
    [Fact]
    public void Policy_WhenCreateWithInvalidName_ShouldFail()
    {
        //Arrange & Act
        var policy = Policy.Create(
            "",
            StaticValues.PolicyStatic.Description,
            policyItems: StaticValues.PolicyStatic.EmptyPolicyItems);

        //Assert
        policy.IsError.Should().BeTrue();
        policy.FirstError.Code.Should().Be(PolicyErrors.InvalidPolicyName);
    }

    /// <summary>
    /// policy must have all policy types
    /// </summary>
    [Fact]
    public void Policy_WhenCreateWithInvalidDescription_ShouldFail()
    {
        //Arrange & Act
        var policy = Policy.Create(
            StaticValues.PolicyStatic.Name,
            "",
            policyItems: StaticValues.PolicyStatic.EmptyPolicyItems);

        //Assert
        policy.IsError.Should().BeTrue();
        policy.FirstError.Code.Should().Be(PolicyErrors.InvalidPolicyDescription);
    }

    /// <summary>
    /// policy must have all policy types
    /// </summary>
    [Fact]
    public void Policy_WhenCreate_ShouldHaveAtLeastOneActivePolicyItem()
    {
        //Arrange & Act
        var policy = Policy.Create(
            StaticValues.PolicyStatic.Name,
            StaticValues.PolicyStatic.Description,
            policyItems: StaticValues.PolicyStatic.EmptyPolicyItems);

        //Assert
        policy.IsError.Should().BeTrue();
        policy.FirstError.Code.Should().Be(PolicyErrors.NoPolicyItems);
    }

    /// <summary>
    /// PolicyItem_MustHaveValidType
    /// </summary>
    [Fact]
    public void PolicyItem_WhenCreate_ShouldHaveValidType()
    {
        //Arrange & Act
        var policyType = "Invalid Type";
        var policyItem = PolicyItem.Create(policyType, "Zero");

        //Assert
        policyItem.IsError.Should().BeTrue();
        policyItem.Errors.First().Code.Should().Be(PolicyItemErrors.InvalidType);
    }

    /// <summary>
    /// Policy_CannotHaveDuplicatePolicyItemTypes
    /// </summary>
    [Fact]
    public void Policy_WhenCreate_ShouldNotHaveDuplicatePolicyItemTypes()
    {
        //Arrange
        var policyItem1 = PolicyFactory.CreatePolicyItem(PolicyType.TransferIn);
        var policyItem2 = PolicyFactory.CreatePolicyItem(PolicyType.TransferIn);

        //Act
        var policy = Policy.Create(
            StaticValues.PolicyStatic.Name,
            StaticValues.PolicyStatic.Description,
            [policyItem1, policyItem2]);

        //Assert
        policy.IsError.Should().BeTrue();
        policy.Errors.First().Code.Should().Be(PolicyErrors.DuplicatePolicyItemTypes);
    }

    /// <summary>
    /// Policy_CannotHaveMinMaxPolicyItemWithoutParent
    /// </summary>
    [Fact]
    public void Policy_WhenCreateChildPolicyWithoutParent_ShouldFail()
    {
        //Arrange
        var policyItem = PolicyFactory.CreatePolicyItem(PolicyType.DepositMinAmount, new MinimumAmountValidatorService.ObjectPermissionModel() { Amount = 100 });

        //Act
        var policy = Policy.Create(
            StaticValues.PolicyStatic.Name,
            StaticValues.PolicyStatic.Description,
            [policyItem]);

        //Assert
        policy.IsError.Should().BeTrue();
        policy.Errors.First().Code.Should().Be(PolicyErrors.ParentPolicyNotFound);
    }
}