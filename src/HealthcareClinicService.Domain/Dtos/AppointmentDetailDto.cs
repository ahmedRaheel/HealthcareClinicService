namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the detailed Appointment DTO used only when children/parents are explicitly requested.
/// </summary>
public sealed record AppointmentDetailDto(Guid Id, Guid PatientId, Guid DoctorId, DateTime AppointmentDate, string Status, PrescriptionDto? Prescription, PatientDto? Patient, DoctorDto? Doctor);