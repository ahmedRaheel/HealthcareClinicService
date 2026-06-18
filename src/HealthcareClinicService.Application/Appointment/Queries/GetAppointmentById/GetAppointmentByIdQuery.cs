using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Appointment.Queries.GetAppointmentById;
/// <summary>
/// Represents the GetAppointmentByIdQuery request.
/// </summary>
public sealed record GetAppointmentByIdQuery(Guid Id) : IRequest<Result<AppointmentDto?>>;