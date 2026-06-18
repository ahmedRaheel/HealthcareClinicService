using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Commands;
/// <summary>
/// Provides write operations for Invoice.
/// </summary>
public interface IInvoiceCommandRepository
{
    public /// <summary>
    /// Inserts a Invoice entity asynchronously.
    /// </summary>
    Task InsertAsync(InvoiceEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Updates a Invoice entity asynchronously.
    /// </summary>
    Task UpdateAsync(Guid id, InvoiceEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes a Invoice entity asynchronously.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes Invoice children first and then the parent asynchronously.
    /// </summary>
    Task DeleteWithChildrenAsync(Guid id, CancellationToken cancellationToken = default);
}