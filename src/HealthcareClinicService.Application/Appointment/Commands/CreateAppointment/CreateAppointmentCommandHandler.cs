using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Appointment.Commands.CreateAppointment;
public sealed class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, Result<AppointmentDto>>
{
    private readonly IAppointmentCommandRepository _commands;
    private readonly IAppointmentQueryRepository _query;
    public CreateAppointmentCommandHandler(IAppointmentCommandRepository commands, IAppointmentQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<AppointmentDto>> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        var entity = AppointmentEntity.Create(request.PatientId, request.DoctorId, request.AppointmentDate, request.Status);
        await _commands.InsertAsync(entity, cancellationToken);
        var response = new AppointmentDto(entity.Id, entity.PatientId, entity.DoctorId, entity.AppointmentDate, entity.Status);
        return Result.Success(response, "Appointment successfully created.");
    }
}