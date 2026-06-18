using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Appointment.Commands.DeleteAppointment;
/// <summary>
/// Represents the DeleteAppointmentCommand request.
/// </summary>
public sealed record DeleteAppointmentCommand(Guid Id) : IRequest<Result<Unit>>;