using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Application.Abstractions.Persistence;

namespace HealthcareClinicService.Infrastructure.Data.Commands;
public sealed class AppointmentCommandRepository : IAppointmentCommandRepository
{
    private readonly IApplicationDbContext _context;
    public AppointmentCommandRepository(IApplicationDbContext context) => _context = context;
    public async Task InsertAsync(AppointmentEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<AppointmentEntity>().AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Guid id, AppointmentEntity entity, CancellationToken cancellationToken = default)
    {
        _context.Set<AppointmentEntity>().Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<AppointmentEntity>().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
        if (entity is null)
            return;
        _context.Set<AppointmentEntity>().Remove(entity);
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