using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Appointment.Commands.DeleteAppointment;
public sealed class DeleteAppointmentCommandHandler : IRequestHandler<DeleteAppointmentCommand, Result<Unit>>
{
    private readonly IAppointmentCommandRepository _commands;
    private readonly IAppointmentQueryRepository _query;
    public DeleteAppointmentCommandHandler(IAppointmentCommandRepository commands, IAppointmentQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<Unit>> Handle(DeleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetEntityByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Errors.NotFound<Unit>("Appointment with ID {request.Id} was not found.");
        await _commands.DeleteAsync(request.Id, cancellationToken);
        return Result.Success(Unit.Value, "Appointment successfully deleted.");
    }
}