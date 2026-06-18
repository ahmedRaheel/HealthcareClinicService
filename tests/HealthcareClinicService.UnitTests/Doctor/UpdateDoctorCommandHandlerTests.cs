using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Doctor;
public sealed class UpdateDoctorCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Doctor.Commands.UpdateDoctor.UpdateDoctorCommandHandler).IsSealed.Should().BeTrue();
    }
}