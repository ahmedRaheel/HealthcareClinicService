namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the flat Appointment data transfer object. It intentionally excludes parent/child navigation data.
/// </summary>
public sealed record AppointmentDto(Guid Id, Guid PatientId, Guid DoctorId, DateTime AppointmentDate, string Status);