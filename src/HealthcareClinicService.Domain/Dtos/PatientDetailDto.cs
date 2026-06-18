namespace HealthcareClinicService.Domain.Dtos;
/// <summary>
/// Represents the detailed Patient DTO used only when children/parents are explicitly requested.
/// </summary>
public sealed record PatientDetailDto(Guid Id, string Name, string PhoneNumber, IReadOnlyList<AppointmentDto> Appointments, IReadOnlyList<InvoiceDto> Invoices);