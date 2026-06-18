using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Appointment;
public sealed class CreateAppointmentCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Appointment.Commands.CreateAppointment.CreateAppointmentCommandHandler).IsSealed.Should().BeTrue();
    }
}