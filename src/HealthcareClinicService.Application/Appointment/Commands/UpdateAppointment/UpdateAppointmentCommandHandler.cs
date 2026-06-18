using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Appointment.Commands.UpdateAppointment;
public sealed class UpdateAppointmentCommandHandler : IRequestHandler<UpdateAppointmentCommand, Result<Unit>>
{
    private readonly IAppointmentCommandRepository _commands;
    private readonly IAppointmentQueryRepository _query;
    public UpdateAppointmentCommandHandler(IAppointmentCommandRepository commands, IAppointmentQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Appointment with ID {request.Id} was not found.");
        entity.Update(request.PatientId, request.DoctorId, request.AppointmentDate, request.Status);
        await _commands.UpdateAsync(request.Id, entity, cancellationToken);
        return Result.Success(Unit.Value, "Appointment successfully updated.");
    }
}