# HealthcareClinicService generation summary

Architecture: `OnionArchitecture`
API style: `Controller`
Persistence: `EfOnly`

## Entities
- `Patient` → table `Patients`
  - OneToMany → `Appointment`
  - OneToMany → `Invoice`
- `Doctor` → table `Doctors`
  - OneToMany → `Appointment`
- `Appointment` → table `Appointments`
  - OneToOne → `Prescription`
  - ManyToOne → `Patient`
  - ManyToOne → `Doctor`
- `Prescription` → table `Prescriptions`
  - OneToOne → `Appointment`
- `Invoice` → table `Invoices`
  - ManyToOne → `Patient`

Generated files: `200`

## Quality gates
- Build validation enabled
- Architecture rules enabled
- ADR output enabled
- Environment appsettings generated