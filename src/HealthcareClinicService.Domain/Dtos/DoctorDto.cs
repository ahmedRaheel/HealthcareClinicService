namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the flat Doctor data transfer object. It intentionally excludes parent/child navigation data.
/// </summary>
public sealed record DoctorDto(Guid Id, string Name, string Specialization);