using FluentValidation;

namespace HealthcareClinicService.Application.Prescription.Commands.UpdatePrescription;
public sealed class UpdatePrescriptionCommandValidator : AbstractValidator<UpdatePrescriptionCommand>
{
    public UpdatePrescriptionCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
        RuleFor(x => x.AppointmentId).NotNull();
        RuleFor(x => x.Notes).NotEmpty().MaximumLength(200);
    }
}