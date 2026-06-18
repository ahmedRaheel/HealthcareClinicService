using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Domain.Interfaces.Commands;
/// <summary>
/// Provides write operations for Appointment.
/// </summary>
public interface IAppointmentCommandRepository
{
    public /// <summary>
    /// Inserts a Appointment entity asynchronously.
    /// </summary>
    Task InsertAsync(AppointmentEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Updates a Appointment entity asynchronously.
    /// </summary>
    Task UpdateAsync(Guid id, AppointmentEntity entity, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes a Appointment entity asynchronously.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    public /// <summary>
    /// Deletes Appointment children first and then the parent asynchronously.
    /// </summary>
    Task DeleteWithChildrenAsync(Guid id, CancellationToken cancellationToken = default);
}