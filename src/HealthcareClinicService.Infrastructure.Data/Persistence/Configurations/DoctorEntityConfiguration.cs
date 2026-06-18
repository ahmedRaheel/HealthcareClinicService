using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Infrastructure.Data.Persistence.Configurations;
public sealed class DoctorEntityConfiguration : IEntityTypeConfiguration<DoctorEntity>
{
    public void Configure(EntityTypeBuilder<DoctorEntity> builder)
    {
        builder.ToTable("Doctors");
        builder.HasKey(x => x.Id);
        builder.HasMany(x => x.Appointments).WithOne().HasForeignKey("DoctorId").OnDelete(DeleteBehavior.Restrict);
    }
}