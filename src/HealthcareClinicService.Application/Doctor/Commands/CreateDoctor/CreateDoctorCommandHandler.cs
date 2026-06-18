using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Commands.CreateDoctor;
public sealed class CreateDoctorCommandHandler : IRequestHandler<CreateDoctorCommand, Result<DoctorDto>>
{
    private readonly IDoctorCommandRepository _commands;
    private readonly IDoctorQueryRepository _query;
    public CreateDoctorCommandHandler(IDoctorCommandRepository commands, IDoctorQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<DoctorDto>> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
    {
        var entity = DoctorEntity.Create(request.Name, request.Specialization);
        await _commands.InsertAsync(entity, cancellationToken);
        var response = new DoctorDto(entity.Id, entity.Name, entity.Specialization);
        return Result.Success(response, "Doctor successfully created.");
    }
}