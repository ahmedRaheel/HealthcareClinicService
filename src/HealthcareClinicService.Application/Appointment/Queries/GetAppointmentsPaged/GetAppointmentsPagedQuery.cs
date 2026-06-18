using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Appointment.Queries.GetAppointmentsPaged;
/// <summary>
/// Represents the GetAppointmentsPagedQuery request.
/// </summary>
public sealed record GetAppointmentsPagedQuery(int PageNumber, int PageSize, string? Search) : IRequest<Result<PagedResult<AppointmentDto>>>;