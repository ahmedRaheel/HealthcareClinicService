using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionsPaged;
public sealed class GetPrescriptionsPagedQueryHandler : IRequestHandler<GetPrescriptionsPagedQuery, Result<PagedResult<PrescriptionDto>>>
{
    private readonly IPrescriptionQueryRepository _query;
    public GetPrescriptionsPagedQueryHandler(IPrescriptionQueryRepository query) => _query = query;
    public async Task<Result<PagedResult<PrescriptionDto>>> Handle(GetPrescriptionsPagedQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetPagedAsync(request.PageNumber, request.PageSize, request.Search, cancellationToken);
        return Result.Success(value, "Prescription retrieved successfully.");
    }
}