using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Commands.UpdateInvoice;
public sealed class UpdateInvoiceCommandHandler : IRequestHandler<UpdateInvoiceCommand, Result<Unit>>
{
    private readonly IInvoiceCommandRepository _commands;
    private readonly IInvoiceQueryRepository _query;
    public UpdateInvoiceCommandHandler(IInvoiceCommandRepository commands, IInvoiceQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Invoice with ID {request.Id} was not found.");
        entity.Update(request.PatientId, request.Amount);
        await _commands.UpdateAsync(request.Id, entity, cancellationToken);
        return Result.Success(Unit.Value, "Invoice successfully updated.");
    }
}