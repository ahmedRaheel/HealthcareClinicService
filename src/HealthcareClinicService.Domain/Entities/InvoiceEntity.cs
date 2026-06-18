namespace HealthcareClinicService.Domain.Entities;
/// <summary>
/// Represents the Invoice domain entity.
/// </summary>
public sealed class InvoiceEntity
{
    /// <summary>
    /// Gets the Id value.
    /// </summary>
    public Guid Id { get; private set; }
    /// <summary>
    /// Gets the PatientId value.
    /// </summary>
    public Guid PatientId { get; private set; }
    /// <summary>
    /// Gets the Amount value.
    /// </summary>
    public decimal Amount { get; private set; }
    /// <summary>
    /// Gets related Patient.
    /// </summary>
    public PatientEntity Patient { get; private set; }

    /// <summary>
    /// Initializes a new instance of the InvoiceEntity class for EF Core.
    /// </summary>
    private InvoiceEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of the InvoiceEntity class.
    /// </summary>
    private InvoiceEntity(Guid patientId, decimal amount)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Amount = amount;
    }

    /// <summary>
    /// Creates a new InvoiceEntity.
    /// </summary>
    public static InvoiceEntity Create(Guid patientId, decimal amount)
    {
        return new InvoiceEntity(patientId, amount);
    }

    /// <summary>
    /// Updates the InvoiceEntity state.
    /// </summary>
    public void Update(Guid patientId, decimal amount)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Amount = amount;
    }
}