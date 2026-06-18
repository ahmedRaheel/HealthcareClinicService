using NetArchTest.Rules;
using Xunit;

namespace HealthcareClinicService.ArchitectureTests;
public sealed class LayerDependencyTests
{
    [Fact]
    public void Domain_Should_Not_Depend_On_Application()
    {
        var result = Types.InAssembly(typeof(HealthcareClinicService.Domain.Shared.Result).Assembly).ShouldNot().HaveDependencyOn("HealthcareClinicService.Application").GetResult();
        Assert.True(result.IsSuccessful);
    }
}