using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Application.Abstractions.Persistence;

namespace HealthcareClinicService.Infrastructure.Data.Queries;
public sealed class PatientQueryRepository : IPatientQueryRepository
{
    private readonly IApplicationDbContext _context;
    public PatientQueryRepository(IApplicationDbContext context) => _context = context;
    public async Task<PatientEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PatientEntity>().AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
    }

    public async Task<PatientDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PatientEntity>().AsNoTracking().Where(x => x.Id.Equals(id)).Select(x => new PatientDto(x.Id, x.Name, x.PhoneNumber)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PatientDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<PatientEntity>().AsNoTracking().AsSplitQuery().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
        return entity is null ? null : new PatientDetailDto(entity.Id, entity.Name, entity.PhoneNumber, Array.Empty<AppointmentDto>(), Array.Empty<InvoiceDto>());
    }

    public async Task<PatientDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PatientEntity>().AsNoTracking().Where(x => EF.Property<string>(x, "Code") == code).Select(x => new PatientDto(x.Id, x.Name, x.PhoneNumber)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<PatientDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<PatientEntity>().AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(x => new PatientDto(x.Id, x.Name, x.PhoneNumber)).ToListAsync(cancellationToken);
        return new PagedResult<PatientDto>(items, pageNumber, pageSize, total);
    }
}