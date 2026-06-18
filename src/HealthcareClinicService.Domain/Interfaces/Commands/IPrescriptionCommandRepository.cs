using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Commands;
/// <summary>
/// Provides write operations for Prescription.
/// </summary>
public interface IPrescriptionCommandRepository
{
    public /// <summary>
    /// Inserts a Prescription entity asynchronously.
    /// </summary>
    Task InsertAsync(PrescriptionEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Updates a Prescription entity asynchronously.
    /// </summary>
    Task UpdateAsync(Guid id, PrescriptionEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes a Prescription entity asynchronously.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes Prescription children first and then the parent asynchronously.
    /// </summary>
    Task DeleteWithChildrenAsync(Guid id, CancellationToken cancellationToken = default);
}