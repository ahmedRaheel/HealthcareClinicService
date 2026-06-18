using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionByCode;
public sealed class GetPrescriptionByCodeQueryHandler : IRequestHandler<GetPrescriptionByCodeQuery, Result<PrescriptionDto?>>
{
    private readonly IPrescriptionQueryRepository _query;
    public GetPrescriptionByCodeQueryHandler(IPrescriptionQueryRepository query) => _query = query;
    public async Task<Result<PrescriptionDto?>> Handle(GetPrescriptionByCodeQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByCodeAsync(request.Code, cancellationToken);
        if (value is null)
            return Errors.NotFound<PrescriptionDto?>("Prescription with ID {request.Code} was not found.");
        return Result.Success(value, "Prescription retrieved successfully.");
    }
}