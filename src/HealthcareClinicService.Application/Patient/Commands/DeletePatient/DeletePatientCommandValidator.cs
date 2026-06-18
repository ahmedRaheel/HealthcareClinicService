using FluentValidation;

namespace HealthcareClinicService.Application.Patient.Commands.DeletePatient;
public sealed class DeletePatientCommandValidator : AbstractValidator<DeletePatientCommand>
{
    public DeletePatientCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
    }
}