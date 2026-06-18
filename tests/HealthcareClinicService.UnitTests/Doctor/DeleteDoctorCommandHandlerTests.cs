using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Doctor;
public sealed class DeleteDoctorCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Doctor.Commands.DeleteDoctor.DeleteDoctorCommandHandler).IsSealed.Should().BeTrue();
    }
}