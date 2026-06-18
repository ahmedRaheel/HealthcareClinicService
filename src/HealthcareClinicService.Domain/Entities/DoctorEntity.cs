namespace HealthcareClinicService.Domain.Entities;
/// <summary>
/// Represents the Doctor domain entity.
/// </summary>
public sealed class DoctorEntity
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
    /// Gets the Specialization value.
    /// </summary>
    public string Specialization { get; private set; } = string.Empty;
    /// <summary>
    /// Gets related Appointments.
    /// </summary>
    public ICollection<AppointmentEntity> Appointments { get; private set; } = new List<AppointmentEntity>();

    /// <summary>
    /// Initializes a new instance of the DoctorEntity class for EF Core.
    /// </summary>
    private DoctorEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of the DoctorEntity class.
    /// </summary>
    private DoctorEntity(string name, string specialization)
    {
        Id = Guid.NewGuid();
        Name = name;
        Specialization = specialization;
    }

    /// <summary>
    /// Creates a new DoctorEntity.
    /// </summary>
    public static DoctorEntity Create(string name, string specialization)
    {
        return new DoctorEntity(name, specialization);
    }

    /// <summary>
    /// Updates the DoctorEntity state.
    /// </summary>
    public void Update(string name, string specialization)
    {
        Id = Guid.NewGuid();
        Name = name;
        Specialization = specialization;
    }
}