using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Queries.GetDoctorsPaged;
public sealed class GetDoctorsPagedQueryHandler : IRequestHandler<GetDoctorsPagedQuery, Result<PagedResult<DoctorDto>>>
{
    private readonly IDoctorQueryRepository _query;
    public GetDoctorsPagedQueryHandler(IDoctorQueryRepository query) => _query = query;
    public async Task<Result<PagedResult<DoctorDto>>> Handle(GetDoctorsPagedQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetPagedAsync(request.PageNumber, request.PageSize, request.Search, cancellationToken);
        return Result.Success(value, "Doctor retrieved successfully.");
    }
}