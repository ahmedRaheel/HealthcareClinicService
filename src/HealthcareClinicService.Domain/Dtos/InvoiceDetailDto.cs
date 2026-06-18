namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the detailed Invoice DTO used only when children/parents are explicitly requested.
/// </summary>
public sealed record InvoiceDetailDto(Guid Id, Guid PatientId, decimal Amount, PatientDto? Patient);