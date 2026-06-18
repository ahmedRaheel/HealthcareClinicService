using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Appointment.Commands.CreateAppointment;
/// <summary>
/// Represents the CreateAppointmentCommand request.
/// </summary>
public sealed record CreateAppointmentCommand(Guid PatientId, Guid DoctorId, DateTime AppointmentDate, string Status) : IRequest<Result<AppointmentDto>>;