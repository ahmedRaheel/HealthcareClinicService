namespace HealthcareClinicService.Domain.Entities;
/// <summary>
/// Represents the Patient domain entity.
/// </summary>
public sealed class PatientEntity
{
    /// <summary>
    /// Gets the Id value.
    /// </summary>
    public Guid Id { get; private set; }
    /// <summary>
    /// Gets the Name value.
    /// </summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>
    /// Gets the PhoneNumber value.
    /// </summary>
    public string PhoneNumber { get; private set; } = string.Empty;
    /// <summary>
    /// Gets related Appointments.
    /// </summary>
    public ICollection<AppointmentEntity> Appointments { get; private set; } = new List<AppointmentEntity>();
    /// <summary>
    /// Gets related Invoices.
    /// </summary>
    public ICollection<InvoiceEntity> Invoices { get; private set; } = new List<InvoiceEntity>();

    /// <summary>
    /// Initializes a new instance of the PatientEntity class for EF Core.
    /// </summary>
    private PatientEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of the PatientEntity class.
    /// </summary>
    private PatientEntity(string name, string phoneNumber)
    {
        Id = Guid.NewGuid();
        Name = name;
        PhoneNumber = phoneNumber;
    }

    /// <summary>
    /// Creates a new PatientEntity.
    /// </summary>
    public static PatientEntity Create(string name, string phoneNumber)
    {
        return new PatientEntity(name, phoneNumber);
    }

    /// <summary>
    /// Updates the PatientEntity state.
    /// </summary>
    public void Update(string name, string phoneNumber)
    {
        Id = Guid.NewGuid();
        Name = name;
        PhoneNumber = phoneNumber;
    }
}