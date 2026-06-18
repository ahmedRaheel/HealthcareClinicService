using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HealthcareClinicService.Infrastructure.Data.Persistence.Context;
public sealed class ApplicationDbFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=HealthcareClinicServiceDb;Trusted_Connection=True;MultipleActiveResultSets=true").Options;
        return new ApplicationDbContext(options);
    }
}