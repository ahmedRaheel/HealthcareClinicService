namespace HealthcareClinicService.Domain.Entities;
/// <summary>
/// Represents the Prescription domain entity.
/// </summary>
public sealed class PrescriptionEntity
{
    /// <summary>
    /// Gets the Id value.
    /// </summary>
    public Guid Id { get; private set; }
    /// <summary>
    /// Gets the AppointmentId value.
    /// </summary>
    public Guid AppointmentId { get; private set; }
    /// <summary>
    /// Gets the Notes value.
    /// </summary>
    public string Notes { get; private set; } = string.Empty;
    /// <summary>
    /// Gets related Appointment.
    /// </summary>
    public AppointmentEntity Appointment { get; private set; }

    /// <summary>
    /// Initializes a new instance of the PrescriptionEntity class for EF Core.
    /// </summary>
    private PrescriptionEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of the PrescriptionEntity class.
    /// </summary>
    private PrescriptionEntity(Guid appointmentId, string notes)
    {
        Id = Guid.NewGuid();
        AppointmentId = appointmentId;
        Notes = notes;
    }

    /// <summary>
    /// Creates a new PrescriptionEntity.
    /// </summary>
    public static PrescriptionEntity Create(Guid appointmentId, string notes)
    {
        return new PrescriptionEntity(appointmentId, notes);
    }

    /// <summary>
    /// Updates the PrescriptionEntity state.
    /// </summary>
    public void Update(Guid appointmentId, string notes)
    {
        Id = Guid.NewGuid();
        AppointmentId = appointmentId;
        Notes = notes;
    }
}