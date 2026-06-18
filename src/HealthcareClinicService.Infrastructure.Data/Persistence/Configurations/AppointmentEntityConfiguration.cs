using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Infrastructure.Data.Persistence.Configurations;
public sealed class AppointmentEntityConfiguration : IEntityTypeConfiguration<AppointmentEntity>
{
    public void Configure(EntityTypeBuilder<AppointmentEntity> builder)
    {
        builder.ToTable("Appointments");
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Prescription).WithOne().OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Patient).WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Doctor).WithMany().HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);
    }
}