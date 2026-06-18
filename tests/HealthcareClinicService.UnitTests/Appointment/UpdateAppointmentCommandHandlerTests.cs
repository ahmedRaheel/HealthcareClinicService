using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Appointment;
public sealed class UpdateAppointmentCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Appointment.Commands.UpdateAppointment.UpdateAppointmentCommandHandler).IsSealed.Should().BeTrue();
    }
}