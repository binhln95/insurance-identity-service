using System.Reflection;
using FluentAssertions;
using NetArchTest.Rules;

namespace Identity.UnitTests.Architecture;

/// <summary>Enforces the Clean Architecture dependency rule: dependencies only point inwards.</summary>
public class LayerDependencyTests
{
    private const string DomainNs = "Identity.Domain";
    private const string ApplicationNs = "Identity.Application";
    private const string InfrastructureNs = "Identity.Infrastructure";
    private const string ApiNs = "Identity.Api";

    private static readonly Assembly DomainAssembly = typeof(Identity.Domain.Common.IDomainEvent).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Identity.Application.DependencyInjection).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Identity.Infrastructure.DependencyInjection).Assembly;

    [Fact]
    public void Domain_does_not_depend_on_other_layers_or_frameworks()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(ApplicationNs, InfrastructureNs, ApiNs, "MediatR", "FluentValidation", "Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Failing(result));
    }

    [Fact]
    public void Application_does_not_depend_on_infrastructure_or_api()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(InfrastructureNs, ApiNs, "Microsoft.EntityFrameworkCore", "HotChocolate")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Failing(result));
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_api()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNs)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Failing(result));
    }

    [Fact]
    public void Handlers_are_sealed_and_live_in_application()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .HaveNameEndingWith("Handler")
            .Should()
            .BeSealed()
            .And()
            .ResideInNamespaceStartingWith($"{ApplicationNs}.Features")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Failing(result));
    }

    private static string Failing(TestResult result) =>
        "violating types: " + string.Join(", ", result.FailingTypeNames ?? []);
}
