using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Commands.DeleteInvoice;
public sealed class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, Result<Unit>>
{
    private readonly IInvoiceCommandRepository _commands;
    private readonly IInvoiceQueryRepository _query;
    public DeleteInvoiceCommandHandler(IInvoiceCommandRepository commands, IInvoiceQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Invoice with ID {request.Id} was not found.");
        await _commands.DeleteAsync(request.Id, cancellationToken);
        return Result.Success(Unit.Value, "Invoice successfully deleted.");
    }
}