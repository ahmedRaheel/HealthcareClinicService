using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Queries;
/// <summary>
/// Provides read operations for Doctor.
/// </summary>
public interface IDoctorQueryRepository
{
    public /// <summary>
    /// Gets a Doctor domain entity by id asynchronously.
    /// </summary>
    Task<DoctorEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a flat Doctor by id asynchronously.
    /// </summary>
    Task<DoctorDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a detailed Doctor graph by id asynchronously when the caller explicitly needs children/parents.
    /// </summary>
    Task<DoctorDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a Doctor by code asynchronously.
    /// </summary>
    Task<DoctorDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets paged Doctor records asynchronously.
    /// </summary>
    Task<PagedResult<DoctorDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default);
}