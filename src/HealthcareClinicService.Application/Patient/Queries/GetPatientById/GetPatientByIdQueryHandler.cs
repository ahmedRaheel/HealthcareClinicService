using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Queries.GetPatientById;
public sealed class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, Result<PatientDto?>>
{
    private readonly IPatientQueryRepository _query;
    public GetPatientByIdQueryHandler(IPatientQueryRepository query) => _query = query;
    public async Task<Result<PatientDto?>> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (value is null)
            return Errors.NotFound<PatientDto?>("Patient with ID {request.Id} was not found.");
        return Result.Success(value, "Patient retrieved successfully.");
    }
}