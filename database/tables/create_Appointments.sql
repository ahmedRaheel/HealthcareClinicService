CREATE TABLE Appointments (
    Id uniqueidentifier NOT NULL,
    PatientId uniqueidentifier NOT NULL,
    DoctorId uniqueidentifier NOT NULL,
    AppointmentDate datetime2 NOT NULL,
    Status nvarchar(200) NOT NULL
);
