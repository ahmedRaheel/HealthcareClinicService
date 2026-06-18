using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Commands;
/// <summary>
/// Provides write operations for Doctor.
/// </summary>
public interface IDoctorCommandRepository
{
    public /// <summary>
    /// Inserts a Doctor entity asynchronously.
    /// </summary>
    Task InsertAsync(DoctorEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Updates a Doctor entity asynchronously.
    /// </summary>
    Task UpdateAsync(Guid id, DoctorEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes a Doctor entity asynchronously.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes Doctor children first and then the parent asynchronously.
    /// </summary>
    Task DeleteWithChildrenAsync(Guid id, CancellationToken cancellationToken = default);
}