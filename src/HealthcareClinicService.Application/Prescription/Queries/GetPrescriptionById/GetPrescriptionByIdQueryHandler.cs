using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionById;
public sealed class GetPrescriptionByIdQueryHandler : IRequestHandler<GetPrescriptionByIdQuery, Result<PrescriptionDto?>>
{
    private readonly IPrescriptionQueryRepository _query;
    public GetPrescriptionByIdQueryHandler(IPrescriptionQueryRepository query) => _query = query;
    public async Task<Result<PrescriptionDto?>> Handle(GetPrescriptionByIdQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (value is null)
            return Errors.NotFound<PrescriptionDto?>("Prescription with ID {request.Id} was not found.");
        return Result.Success(value, "Prescription retrieved successfully.");
    }
}