using Microsoft.EntityFrameworkCore;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Application.Abstractions.Persistence;

namespace HealthcareClinicService.Infrastructure.Data.Queries;
public sealed class AppointmentQueryRepository : IAppointmentQueryRepository
{
    private readonly IApplicationDbContext _context;
    public AppointmentQueryRepository(IApplicationDbContext context) => _context = context;
    public async Task<AppointmentEntity?> GetEntityByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AppointmentEntity>().AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
    }

    public async Task<AppointmentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AppointmentEntity>().AsNoTracking().Where(x => x.Id.Equals(id)).Select(x => new AppointmentDto(x.Id, x.PatientId, x.DoctorId, x.AppointmentDate, x.Status)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AppointmentDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<AppointmentEntity>().AsNoTracking().AsSplitQuery().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
        return entity is null ? null : new AppointmentDetailDto(entity.Id, entity.PatientId, entity.DoctorId, entity.AppointmentDate, entity.Status, null, null, null);
    }

    public async Task<PagedResult<AppointmentDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<AppointmentEntity>().AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(x => new AppointmentDto(x.Id, x.PatientId, x.DoctorId, x.AppointmentDate, x.Status)).ToListAsync(cancellationToken);
        return new PagedResult<AppointmentDto>(items, pageNumber, pageSize, total);
    }
}