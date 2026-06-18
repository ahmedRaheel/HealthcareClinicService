namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the flat Prescription data transfer object. It intentionally excludes parent/child navigation data.
/// </summary>
public sealed record PrescriptionDto(Guid Id, Guid AppointmentId, string Notes);