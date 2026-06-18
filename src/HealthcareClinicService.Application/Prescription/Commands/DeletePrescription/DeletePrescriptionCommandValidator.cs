using FluentValidation;

namespace HealthcareClinicService.Application.Prescription.Commands.DeletePrescription;
public sealed class DeletePrescriptionCommandValidator : AbstractValidator<DeletePrescriptionCommand>
{
    public DeletePrescriptionCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
    }
}