namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the detailed Doctor DTO used only when children/parents are explicitly requested.
/// </summary>
public sealed record DoctorDetailDto(Guid Id, string Name, string Specialization, IReadOnlyList<AppointmentDto> Appointments);