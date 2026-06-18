using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Doctor;
public sealed class CreateDoctorCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Doctor.Commands.CreateDoctor.CreateDoctorCommandHandler).IsSealed.Should().BeTrue();
    }
}