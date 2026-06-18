using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Appointment.Queries.GetAppointmentsPaged;
public sealed class GetAppointmentsPagedQueryHandler : IRequestHandler<GetAppointmentsPagedQuery, Result<PagedResult<AppointmentDto>>>
{
    private readonly IAppointmentQueryRepository _query;
    public GetAppointmentsPagedQueryHandler(IAppointmentQueryRepository query) => _query = query;
    public async Task<Result<PagedResult<AppointmentDto>>> Handle(GetAppointmentsPagedQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetPagedAsync(request.PageNumber, request.PageSize, request.Search, cancellationToken);
        return Result.Success(value, "Appointment retrieved successfully.");
    }
}