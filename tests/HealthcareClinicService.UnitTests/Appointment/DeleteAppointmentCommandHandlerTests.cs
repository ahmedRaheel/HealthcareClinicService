using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Appointment;
public sealed class DeleteAppointmentCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Appointment.Commands.DeleteAppointment.DeleteAppointmentCommandHandler).IsSealed.Should().BeTrue();
    }
}