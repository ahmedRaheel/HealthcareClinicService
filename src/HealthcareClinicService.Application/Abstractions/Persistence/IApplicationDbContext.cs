using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Application.Abstractions.Persistence;

public interface IApplicationDbContext
{
    DbSet<PatientEntity> Patients { get; }
    DbSet<DoctorEntity> Doctors { get; }
    DbSet<AppointmentEntity> Appointments { get; }
    DbSet<PrescriptionEntity> Prescriptions { get; }
    DbSet<InvoiceEntity> Invoices { get; }

    DbSet<TEntity> Set<TEntity>() where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}