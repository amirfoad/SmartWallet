using FluentAssertions;
using NetArchTest.Rules;

namespace Jahesh.SmartWallet.ArchitectureTests;

public class ArchitectureTests
{
    private const string DomainNamespace = "Jahesh.SmartWallet.Domain";
    private const string ApplicationNamespace = "Jahesh.SmartWallet.Application";
    private const string InfrastructureNamespace = "Jahesh.SmartWallet.Infrastructure";
    private const string PersistenceNamespace = "Jahesh.SmartWallet.Persistence";
    private const string ApiNamespace = "Jahesh.SmartWallet.Api";

    [Fact]
    public void Domain_Should_NotHaveDependenciesOnOtherProjects()
    {
        //Arrange
        var assembly = typeof(Jahesh.SmartWallet.Domain.AssemblyReference).Assembly;

        var otherProjects = new[]{
            ApplicationNamespace,
            InfrastructureNamespace,
            PersistenceNamespace,
            ApiNamespace
        };
        //Act
        var testResult = Types
        .InAssembly(assembly)
         .ShouldNot()
         .HaveDependencyOnAll(otherProjects)
         .GetResult();

        //Assert
        testResult.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_Should_NotHaveDependenciesOnOtherProjects()
    {
        //Arrange
        var assembly = typeof(Jahesh.SmartWallet.Application.AssemblyReference).Assembly;

        var otherProjects = new[]{
            InfrastructureNamespace,
            PersistenceNamespace,
            ApiNamespace
        };
        //Act
        var testResult = Types
        .InAssembly(assembly)
         .ShouldNot()
         .HaveDependencyOnAll(otherProjects)
         .GetResult();

        //Assert
        testResult.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Infrastructure_Should_NotHaveDependenciesOnOtherProjects()
    {
        //Arrange
        var assembly = typeof(Jahesh.SmartWallet.Infrastructure.AssemblyReference).Assembly;

        var otherProjects = new[]{
            ApiNamespace,
            PersistenceNamespace
        };
        //Act
        var testResult = Types
        .InAssembly(assembly)
         .ShouldNot()
         .HaveDependencyOnAll(otherProjects)
         .GetResult();

        //Assert
        testResult.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Persistence_Should_NotHaveDependenciesOnOtherProjects()
    {
        //Arrange
        var assembly = typeof(Jahesh.SmartWallet.Persistence.AssemblyReference).Assembly;

        var otherProjects = new[]{
            InfrastructureNamespace,
            ApiNamespace
        };
        //Act
        var testResult = Types
        .InAssembly(assembly)
         .ShouldNot()
         .HaveDependencyOnAll(otherProjects)
         .GetResult();

        //Assert
        testResult.IsSuccessful.Should().BeTrue();
    }
}