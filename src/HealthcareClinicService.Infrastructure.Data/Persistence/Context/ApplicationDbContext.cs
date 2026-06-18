using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Application.Abstractions.Persistence;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Infrastructure.Data.Persistence.Context;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<PatientEntity> Patients => Set<PatientEntity>();
    public DbSet<DoctorEntity> Doctors => Set<DoctorEntity>();
    public DbSet<AppointmentEntity> Appointments => Set<AppointmentEntity>();
    public DbSet<PrescriptionEntity> Prescriptions => Set<PrescriptionEntity>();
    public DbSet<InvoiceEntity> Invoices => Set<InvoiceEntity>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}