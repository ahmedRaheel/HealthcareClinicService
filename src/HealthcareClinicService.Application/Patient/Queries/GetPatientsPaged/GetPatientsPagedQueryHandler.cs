using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Queries.GetPatientsPaged;
public sealed class GetPatientsPagedQueryHandler : IRequestHandler<GetPatientsPagedQuery, Result<PagedResult<PatientDto>>>
{
    private readonly IPatientQueryRepository _query;
    public GetPatientsPagedQueryHandler(IPatientQueryRepository query) => _query = query;
    public async Task<Result<PagedResult<PatientDto>>> Handle(GetPatientsPagedQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetPagedAsync(request.PageNumber, request.PageSize, request.Search, cancellationToken);
        return Result.Success(value, "Patient retrieved successfully.");
    }
}