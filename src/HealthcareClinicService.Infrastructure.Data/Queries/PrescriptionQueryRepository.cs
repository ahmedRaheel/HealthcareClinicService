using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Application.Abstractions.Persistence;

namespace HealthcareClinicService.Infrastructure.Data.Queries;
public sealed class PrescriptionQueryRepository : IPrescriptionQueryRepository
{
    private readonly IApplicationDbContext _context;
    public PrescriptionQueryRepository(IApplicationDbContext context) => _context = context;
    public async Task<PrescriptionEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PrescriptionEntity>().AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
    }

    public async Task<PrescriptionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PrescriptionEntity>().AsNoTracking().Where(x => x.Id.Equals(id)).Select(x => new PrescriptionDto(x.Id, x.AppointmentId, x.Notes)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PrescriptionDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<PrescriptionEntity>().AsNoTracking().AsSplitQuery().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
        return entity is null ? null : new PrescriptionDetailDto(entity.Id, entity.AppointmentId, entity.Notes, null);
    }

    public async Task<PrescriptionDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PrescriptionEntity>().AsNoTracking().Where(x => EF.Property<string>(x, "Code") == code).Select(x => new PrescriptionDto(x.Id, x.AppointmentId, x.Notes)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<PrescriptionDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<PrescriptionEntity>().AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(x => new PrescriptionDto(x.Id, x.AppointmentId, x.Notes)).ToListAsync(cancellationToken);
        return new PagedResult<PrescriptionDto>(items, pageNumber, pageSize, total);
    }
}