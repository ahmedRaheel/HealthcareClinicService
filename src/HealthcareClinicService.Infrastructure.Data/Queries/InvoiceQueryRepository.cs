using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Application.Abstractions.Persistence;

namespace HealthcareClinicService.Infrastructure.Data.Queries;
public sealed class InvoiceQueryRepository : IInvoiceQueryRepository
{
    private readonly IApplicationDbContext _context;
    public InvoiceQueryRepository(IApplicationDbContext context) => _context = context;
    public async Task<InvoiceEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<InvoiceEntity>().AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
    }

    public async Task<InvoiceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<InvoiceEntity>().AsNoTracking().Where(x => x.Id.Equals(id)).Select(x => new InvoiceDto(x.Id, x.PatientId, x.Amount)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<InvoiceDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<InvoiceEntity>().AsNoTracking().AsSplitQuery().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
        return entity is null ? null : new InvoiceDetailDto(entity.Id, entity.PatientId, entity.Amount, null);
    }

    public async Task<InvoiceDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Set<InvoiceEntity>().AsNoTracking().Where(x => EF.Property<string>(x, "Code") == code).Select(x => new InvoiceDto(x.Id, x.PatientId, x.Amount)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<InvoiceDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<InvoiceEntity>().AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(x => new InvoiceDto(x.Id, x.PatientId, x.Amount)).ToListAsync(cancellationToken);
        return new PagedResult<InvoiceDto>(items, pageNumber, pageSize, total);
    }
}