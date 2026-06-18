using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Commands.UpdateDoctor;
public sealed class UpdateDoctorCommandHandler : IRequestHandler<UpdateDoctorCommand, Result<Unit>>
{
    private readonly IDoctorCommandRepository _commands;
    private readonly IDoctorQueryRepository _query;
    public UpdateDoctorCommandHandler(IDoctorCommandRepository commands, IDoctorQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(UpdateDoctorCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Doctor with ID {request.Id} was not found.");
        entity.Update(request.Name, request.Specialization);
        await _commands.UpdateAsync(request.Id, entity, cancellationToken);
        return Result.Success(Unit.Value, "Doctor successfully updated.");
    }
}