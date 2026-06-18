using FluentValidation;

namespace HealthcareClinicService.Application.Appointment.Commands.DeleteAppointment;
public sealed class DeleteAppointmentCommandValidator : AbstractValidator<DeleteAppointmentCommand>
{
    public DeleteAppointmentCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
    }
}