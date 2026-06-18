using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Queries.GetDoctorById;
/// <summary>
/// Represents the GetDoctorByIdQuery request.
/// </summary>
public sealed record GetDoctorByIdQuery(Guid Id) : IRequest<Result<DoctorDto?>>;