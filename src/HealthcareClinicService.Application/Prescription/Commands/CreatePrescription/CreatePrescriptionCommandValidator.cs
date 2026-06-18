using FluentValidation;

namespace HealthcareClinicService.Application.Prescription.Commands.CreatePrescription;
public sealed class CreatePrescriptionCommandValidator : AbstractValidator<CreatePrescriptionCommand>
{
    public CreatePrescriptionCommandValidator()
    {
        RuleFor(x => x.AppointmentId).NotNull();
        RuleFor(x => x.Notes).NotEmpty().MaximumLength(200);
    }
}