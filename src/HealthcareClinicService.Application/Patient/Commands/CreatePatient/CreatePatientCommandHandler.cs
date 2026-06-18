using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Commands.CreatePatient;
public sealed class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Result<PatientDto>>
{
    private readonly IPatientCommandRepository _commands;
    private readonly IPatientQueryRepository _query;
    public CreatePatientCommandHandler(IPatientCommandRepository commands, IPatientQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<PatientDto>> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        var entity = PatientEntity.Create(request.Name, request.PhoneNumber);
        await _commands.InsertAsync(entity, cancellationToken);
        var response = new PatientDto(entity.Id, entity.Name, entity.PhoneNumber);
        return Result.Success(response, "Patient successfully created.");
    }
}