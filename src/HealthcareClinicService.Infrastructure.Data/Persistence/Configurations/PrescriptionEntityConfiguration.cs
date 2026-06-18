using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HealthcareClinicService.Domain.Entities;

namespace HealthcareClinicService.Infrastructure.Data.Persistence.Configurations;
public sealed class PrescriptionEntityConfiguration : IEntityTypeConfiguration<PrescriptionEntity>
{
    public void Configure(EntityTypeBuilder<PrescriptionEntity> builder)
    {
        builder.ToTable("Prescriptions");
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Appointment).WithOne().HasForeignKey<PrescriptionEntity>(x => x.AppointmentId).OnDelete(DeleteBehavior.Cascade);
    }
}