using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Appointment.Queries.GetAppointmentById;
public sealed class GetAppointmentByIdQueryHandler : IRequestHandler<GetAppointmentByIdQuery, Result<AppointmentDto?>>
{
    private readonly IAppointmentQueryRepository _query;
    public GetAppointmentByIdQueryHandler(IAppointmentQueryRepository query) => _query = query;
    public async Task<Result<AppointmentDto?>> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (value is null)
            return Errors.NotFound<AppointmentDto?>("Appointment with ID {request.Id} was not found.");
        return Result.Success(value, "Appointment retrieved successfully.");
    }
}