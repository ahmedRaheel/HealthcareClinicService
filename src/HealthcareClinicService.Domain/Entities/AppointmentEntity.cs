namespace HealthcareClinicService.Domain.Entities;
/// <summary>
/// Represents the Appointment domain entity.
/// </summary>
public sealed class AppointmentEntity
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
    /// Gets the DoctorId value.
    /// </summary>
    public Guid DoctorId { get; private set; }
    /// <summary>
    /// Gets the AppointmentDate value.
    /// </summary>
    public DateTime AppointmentDate { get; private set; }
    /// <summary>
    /// Gets the Status value.
    /// </summary>
    public string Status { get; private set; } = string.Empty;
    /// <summary>
    /// Gets related Prescription.
    /// </summary>
    public PrescriptionEntity? Prescription { get; private set; }
    /// <summary>
    /// Gets related Patient.
    /// </summary>
    public PatientEntity Patient { get; private set; }
    /// <summary>
    /// Gets related Doctor.
    /// </summary>
    public DoctorEntity Doctor { get; private set; }

    /// <summary>
    /// Initializes a new instance of the AppointmentEntity class for EF Core.
    /// </summary>
    private AppointmentEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of the AppointmentEntity class.
    /// </summary>
    private AppointmentEntity(Guid patientId, Guid doctorId, DateTime appointmentDate, string status)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        DoctorId = doctorId;
        AppointmentDate = appointmentDate;
        Status = status;
    }

    /// <summary>
    /// Creates a new AppointmentEntity.
    /// </summary>
    public static AppointmentEntity Create(Guid patientId, Guid doctorId, DateTime appointmentDate, string status)
    {
        return new AppointmentEntity(patientId, doctorId, appointmentDate, status);
    }

    /// <summary>
    /// Updates the AppointmentEntity state.
    /// </summary>
    public void Update(Guid patientId, Guid doctorId, DateTime appointmentDate, string status)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        DoctorId = doctorId;
        AppointmentDate = appointmentDate;
        Status = status;
    }
}