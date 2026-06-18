using FluentValidation;

namespace HealthcareClinicService.Application.Invoice.Commands.DeleteInvoice;
public sealed class DeleteInvoiceCommandValidator : AbstractValidator<DeleteInvoiceCommand>
{
    public DeleteInvoiceCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
    }
}