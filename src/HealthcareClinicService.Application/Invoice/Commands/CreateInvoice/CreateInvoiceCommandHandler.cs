using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Commands.CreateInvoice;
public sealed class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, Result<InvoiceDto>>
{
    private readonly IInvoiceCommandRepository _commands;
    private readonly IInvoiceQueryRepository _query;
    public CreateInvoiceCommandHandler(IInvoiceCommandRepository commands, IInvoiceQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<InvoiceDto>> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = InvoiceEntity.Create(request.PatientId, request.Amount);
        await _commands.InsertAsync(entity, cancellationToken);
        var response = new InvoiceDto(entity.Id, entity.PatientId, entity.Amount);
        return Result.Success(response, "Invoice successfully created.");
    }
}