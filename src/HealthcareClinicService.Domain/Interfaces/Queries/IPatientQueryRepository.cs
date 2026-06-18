using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Queries;
/// <summary>
/// Provides read operations for Patient.
/// </summary>
public interface IPatientQueryRepository
{
    public /// <summary>
    /// Gets a Patient domain entity by id asynchronously.
    /// </summary>
    Task<PatientEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a flat Patient by id asynchronously.
    /// </summary>
    Task<PatientDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a detailed Patient graph by id asynchronously when the caller explicitly needs children/parents.
    /// </summary>
    Task<PatientDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a Patient by code asynchronously.
    /// </summary>
    Task<PatientDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets paged Patient records asynchronously.
    /// </summary>
    Task<PagedResult<PatientDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default);
}