using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Commands.UpdatePatient;
public sealed class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, Result<Unit>>
{
    private readonly IPatientCommandRepository _commands;
    private readonly IPatientQueryRepository _query;
    public UpdatePatientCommandHandler(IPatientCommandRepository commands, IPatientQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Patient with ID {request.Id} was not found.");
        entity.Update(request.Name, request.PhoneNumber);
        await _commands.UpdateAsync(request.Id, entity, cancellationToken);
        return Result.Success(Unit.Value, "Patient successfully updated.");
    }
}