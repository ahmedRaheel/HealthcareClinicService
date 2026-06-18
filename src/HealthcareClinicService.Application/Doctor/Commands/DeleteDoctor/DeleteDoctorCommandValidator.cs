using FluentValidation;

namespace HealthcareClinicService.Application.Doctor.Commands.DeleteDoctor;
public sealed class DeleteDoctorCommandValidator : AbstractValidator<DeleteDoctorCommand>
{
    public DeleteDoctorCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
    }
}