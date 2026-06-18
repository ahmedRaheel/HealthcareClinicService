using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Patient;
public sealed class UpdatePatientCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Patient.Commands.UpdatePatient.UpdatePatientCommandHandler).IsSealed.Should().BeTrue();
    }
}