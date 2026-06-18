using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Commands.DeletePrescription;
public sealed class DeletePrescriptionCommandHandler : IRequestHandler<DeletePrescriptionCommand, Result<Unit>>
{
    private readonly IPrescriptionCommandRepository _commands;
    private readonly IPrescriptionQueryRepository _query;
    public DeletePrescriptionCommandHandler(IPrescriptionCommandRepository commands, IPrescriptionQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(DeletePrescriptionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Prescription with ID {request.Id} was not found.");
        await _commands.DeleteAsync(request.Id, cancellationToken);
        return Result.Success(Unit.Value, "Prescription successfully deleted.");
    }
}