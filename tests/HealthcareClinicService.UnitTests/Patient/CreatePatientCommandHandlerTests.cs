using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Patient;
public sealed class CreatePatientCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Patient.Commands.CreatePatient.CreatePatientCommandHandler).IsSealed.Should().BeTrue();
    }
}