using FluentValidation;

namespace HealthcareClinicService.Application.Appointment.Commands.UpdateAppointment;
public sealed class UpdateAppointmentCommandValidator : AbstractValidator<UpdateAppointmentCommand>
{
    public UpdateAppointmentCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
        RuleFor(x => x.PatientId).NotNull();
        RuleFor(x => x.DoctorId).NotNull();
        RuleFor(x => x.AppointmentDate).NotNull();
        RuleFor(x => x.Status).NotEmpty().MaximumLength(200);
    }
}