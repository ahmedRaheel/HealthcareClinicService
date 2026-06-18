# Multi-entity relationship generation

This solution contains relationship-aware generation for entities, DTOs, EF Core configuration, repositories, services, and join entities.

| Source | Type | Target | FK / Join |
|---|---|---|---|
| Patient | OneToMany | Appointment | PatientId |
| Patient | OneToMany | Invoice | PatientId |
| Doctor | OneToMany | Appointment | DoctorId |
| Appointment | OneToOne | Prescription | AppointmentId |
| Appointment | ManyToOne | Patient | PatientId |
| Appointment | ManyToOne | Doctor | DoctorId |
| Prescription | OneToOne | Appointment | AppointmentId |
| Invoice | ManyToOne | Patient | PatientId |