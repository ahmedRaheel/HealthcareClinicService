using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Queries;
/// <summary>
/// Provides read operations for Prescription.
/// </summary>
public interface IPrescriptionQueryRepository
{
    public /// <summary>
    /// Gets a Prescription domain entity by id asynchronously.
    /// </summary>
    Task<PrescriptionEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a flat Prescription by id asynchronously.
    /// </summary>
    Task<PrescriptionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a detailed Prescription graph by id asynchronously when the caller explicitly needs children/parents.
    /// </summary>
    Task<PrescriptionDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets a Prescription by code asynchronously.
    /// </summary>
    Task<PrescriptionDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Gets paged Prescription records asynchronously.
    /// </summary>
    Task<PagedResult<PrescriptionDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default);
}