using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Commands.UpdatePrescription;
public sealed class UpdatePrescriptionCommandHandler : IRequestHandler<UpdatePrescriptionCommand, Result<Unit>>
{
    private readonly IPrescriptionCommandRepository _commands;
    private readonly IPrescriptionQueryRepository _query;
    public UpdatePrescriptionCommandHandler(IPrescriptionCommandRepository commands, IPrescriptionQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(UpdatePrescriptionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Prescription with ID {request.Id} was not found.");
        entity.Update(request.AppointmentId, request.Notes);
        await _commands.UpdateAsync(request.Id, entity, cancellationToken);
        return Result.Success(Unit.Value, "Prescription successfully updated.");
    }
}