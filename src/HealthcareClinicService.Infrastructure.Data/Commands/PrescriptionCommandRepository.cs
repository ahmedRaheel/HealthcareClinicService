using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Application.Abstractions.Persistence;

namespace HealthcareClinicService.Infrastructure.Data.Commands;
public sealed class PrescriptionCommandRepository : IPrescriptionCommandRepository
{
    private readonly IApplicationDbContext _context;
    public PrescriptionCommandRepository(IApplicationDbContext context) => _context = context;
    public async Task InsertAsync(PrescriptionEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<PrescriptionEntity>().AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Guid id, PrescriptionEntity entity, CancellationToken cancellationToken = default)
    {
        _context.Set<PrescriptionEntity>().Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<PrescriptionEntity>().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
        if (entity is null)
            return;
        _context.Set<PrescriptionEntity>().Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteWithChildrenAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await DeleteChildrenAsync(id, cancellationToken);
        await DeleteAsync(id, cancellationToken);
    }

    private Task DeleteChildrenAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}