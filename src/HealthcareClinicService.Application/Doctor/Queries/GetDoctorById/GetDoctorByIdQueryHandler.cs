using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Queries.GetDoctorById;
public sealed class GetDoctorByIdQueryHandler : IRequestHandler<GetDoctorByIdQuery, Result<DoctorDto?>>
{
    private readonly IDoctorQueryRepository _query;
    public GetDoctorByIdQueryHandler(IDoctorQueryRepository query) => _query = query;
    public async Task<Result<DoctorDto?>> Handle(GetDoctorByIdQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (value is null)
            return Errors.NotFound<DoctorDto?>("Doctor with ID {request.Id} was not found.");
        return Result.Success(value, "Doctor retrieved successfully.");
    }
}