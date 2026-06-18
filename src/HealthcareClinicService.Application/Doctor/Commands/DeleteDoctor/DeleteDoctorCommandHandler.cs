using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Commands.DeleteDoctor;
public sealed class DeleteDoctorCommandHandler : IRequestHandler<DeleteDoctorCommand, Result<Unit>>
{
    private readonly IDoctorCommandRepository _commands;
    private readonly IDoctorQueryRepository _query;
    public DeleteDoctorCommandHandler(IDoctorCommandRepository commands, IDoctorQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(DeleteDoctorCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Doctor with ID {request.Id} was not found.");
        await _commands.DeleteAsync(request.Id, cancellationToken);
        return Result.Success(Unit.Value, "Doctor successfully deleted.");
    }
}