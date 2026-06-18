using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Queries;
/// <summary>
/// Provides read operations for Appointment.
/// </summary>
public interface IAppointmentQueryRepository
{
    public /// <summary>
    /// Gets a Appointment domain entity by id asynchronously.
    /// </summary>
    Task<AppointmentEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a flat Appointment by id asynchronously.
    /// </summary>
    Task<AppointmentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a detailed Appointment graph by id asynchronously when the caller explicitly needs children/parents.
    /// </summary>
    Task<AppointmentDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets paged Appointment records asynchronously.
    /// </summary>
    Task<PagedResult<AppointmentDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default);
}