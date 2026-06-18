using FluentValidation;

namespace HealthcareClinicService.Application.Appointment.Commands.CreateAppointment;
public sealed class CreateAppointmentCommandValidator : AbstractValidator<CreateAppointmentCommand>
{
    public CreateAppointmentCommandValidator()
    {
        RuleFor(x => x.PatientId).NotNull();
        RuleFor(x => x.DoctorId).NotNull();
        RuleFor(x => x.AppointmentDate).NotNull();
        RuleFor(x => x.Status).NotEmpty().MaximumLength(200);
    }
}