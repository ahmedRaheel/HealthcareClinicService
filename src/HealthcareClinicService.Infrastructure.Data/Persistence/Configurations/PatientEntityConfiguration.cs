using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Infrastructure.Data.Persistence.Configurations;
public sealed class PatientEntityConfiguration : IEntityTypeConfiguration<PatientEntity>
{
    public void Configure(EntityTypeBuilder<PatientEntity> builder)
    {
        builder.ToTable("Patients");
        builder.HasKey(x => x.Id);
        builder.HasMany(x => x.Appointments).WithOne().HasForeignKey("PatientId").OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Invoices).WithOne().HasForeignKey("PatientId").OnDelete(DeleteBehavior.Restrict);
    }
}