using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Application.Abstractions.Persistence;

namespace HealthcareClinicService.Infrastructure.Data.Queries;
public sealed class DoctorQueryRepository : IDoctorQueryRepository
{
    private readonly IApplicationDbContext _context;
    public DoctorQueryRepository(IApplicationDbContext context) => _context = context;
    public async Task<DoctorEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<DoctorEntity>().AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
    }

    public async Task<DoctorDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<DoctorEntity>().AsNoTracking().Where(x => x.Id.Equals(id)).Select(x => new DoctorDto(x.Id, x.Name, x.Specialization)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<DoctorDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<DoctorEntity>().AsNoTracking().AsSplitQuery().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
        return entity is null ? null : new DoctorDetailDto(entity.Id, entity.Name, entity.Specialization, Array.Empty<AppointmentDto>());
    }

    public async Task<DoctorDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Set<DoctorEntity>().AsNoTracking().Where(x => EF.Property<string>(x, "Code") == code).Select(x => new DoctorDto(x.Id, x.Name, x.Specialization)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<DoctorDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<DoctorEntity>().AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(x => new DoctorDto(x.Id, x.Name, x.Specialization)).ToListAsync(cancellationToken);
        return new PagedResult<DoctorDto>(items, pageNumber, pageSize, total);
    }
}