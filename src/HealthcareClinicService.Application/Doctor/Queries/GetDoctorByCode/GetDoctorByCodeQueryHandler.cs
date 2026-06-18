using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Queries.GetDoctorByCode;
public sealed class GetDoctorByCodeQueryHandler : IRequestHandler<GetDoctorByCodeQuery, Result<DoctorDto?>>
{
    private readonly IDoctorQueryRepository _query;
    public GetDoctorByCodeQueryHandler(IDoctorQueryRepository query) => _query = query;
    public async Task<Result<DoctorDto?>> Handle(GetDoctorByCodeQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByCodeAsync(request.Code, cancellationToken);
        if (value is null)
            return Errors.NotFound<DoctorDto?>("Doctor with ID {request.Code} was not found.");
        return Result.Success(value, "Doctor retrieved successfully.");
    }
}