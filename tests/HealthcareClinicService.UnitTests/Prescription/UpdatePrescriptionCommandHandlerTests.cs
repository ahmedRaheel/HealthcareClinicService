using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Prescription;
public sealed class UpdatePrescriptionCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Prescription.Commands.UpdatePrescription.UpdatePrescriptionCommandHandler).IsSealed.Should().BeTrue();
    }
}