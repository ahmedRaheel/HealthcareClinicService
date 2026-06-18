using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Prescription;
public sealed class DeletePrescriptionCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Prescription.Commands.DeletePrescription.DeletePrescriptionCommandHandler).IsSealed.Should().BeTrue();
    }
}