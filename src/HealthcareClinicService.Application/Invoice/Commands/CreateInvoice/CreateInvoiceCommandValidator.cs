using FluentValidation;

namespace HealthcareClinicService.Application.Invoice.Commands.CreateInvoice;
public sealed class CreateInvoiceCommandValidator : AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceCommandValidator()
    {
        RuleFor(x => x.PatientId).NotNull();
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
    }
}