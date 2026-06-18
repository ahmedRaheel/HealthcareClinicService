using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Commands;
/// <summary>
/// Provides write operations for Patient.
/// </summary>
public interface IPatientCommandRepository
{
    public /// <summary>
    /// Inserts a Patient entity asynchronously.
    /// </summary>
    Task InsertAsync(PatientEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Updates a Patient entity asynchronously.
    /// </summary>
    Task UpdateAsync(Guid id, PatientEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes a Patient entity asynchronously.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes Patient children first and then the parent asynchronously.
    /// </summary>
    Task DeleteWithChildrenAsync(Guid id, CancellationToken cancellationToken = default);
}