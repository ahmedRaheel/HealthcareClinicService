namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the flat Patient data transfer object. It intentionally excludes parent/child navigation data.
/// </summary>
public sealed record PatientDto(Guid Id, string Name, string PhoneNumber);