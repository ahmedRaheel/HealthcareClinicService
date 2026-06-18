using HealthcareClinicService.Application.Abstractions.Persistence;

namespace HealthcareClinicService.Infrastructure.Data.Persistence;
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IApplicationDbContext _context;
    public UnitOfWork(IApplicationDbContext context) => _context = context;
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _context.SaveChangesAsync(cancellationToken);
}