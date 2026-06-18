namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the detailed Prescription DTO used only when children/parents are explicitly requested.
/// </summary>
public sealed record PrescriptionDetailDto(Guid Id, Guid AppointmentId, string Notes, AppointmentDto? Appointment);