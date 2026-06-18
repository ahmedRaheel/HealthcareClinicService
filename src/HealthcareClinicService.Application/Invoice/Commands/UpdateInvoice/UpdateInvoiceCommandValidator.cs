using FluentValidation;

namespace HealthcareClinicService.Application.Invoice.Commands.UpdateInvoice;
public sealed class UpdateInvoiceCommandValidator : AbstractValidator<UpdateInvoiceCommand>
{
    public UpdateInvoiceCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
        RuleFor(x => x.PatientId).NotNull();
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
    }
}