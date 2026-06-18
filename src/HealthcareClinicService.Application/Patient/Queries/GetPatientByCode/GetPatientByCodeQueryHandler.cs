using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Queries.GetPatientByCode;
public sealed class GetPatientByCodeQueryHandler : IRequestHandler<GetPatientByCodeQuery, Result<PatientDto?>>
{
    private readonly IPatientQueryRepository _query;
    public GetPatientByCodeQueryHandler(IPatientQueryRepository query) => _query = query;
    public async Task<Result<PatientDto?>> Handle(GetPatientByCodeQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByCodeAsync(request.Code, cancellationToken);
        if (value is null)
            return Errors.NotFound<PatientDto?>("Patient with ID {request.Code} was not found.");
        return Result.Success(value, "Patient retrieved successfully.");
    }
}