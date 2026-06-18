using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Appointment.Commands.UpdateAppointment;
/// <summary>
/// Represents the UpdateAppointmentCommand request.
/// </summary>
public sealed record UpdateAppointmentCommand(Guid Id, Guid PatientId, Guid DoctorId, DateTime AppointmentDate, string Status) : IRequest<Result<Unit>>;