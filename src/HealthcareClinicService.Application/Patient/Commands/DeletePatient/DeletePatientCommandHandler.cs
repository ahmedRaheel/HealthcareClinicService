using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Commands.DeletePatient;
public sealed class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand, Result<Unit>>
{
    private readonly IPatientCommandRepository _commands;
    private readonly IPatientQueryRepository _query;
    public DeletePatientCommandHandler(IPatientCommandRepository commands, IPatientQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(DeletePatientCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Patient with ID {request.Id} was not found.");
        await _commands.DeleteAsync(request.Id, cancellationToken);
        return Result.Success(Unit.Value, "Patient successfully deleted.");
    }
}