using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Queries.GetDoctorByCode;
/// <summary>
/// Represents the GetDoctorByCodeQuery request.
/// </summary>
public sealed record GetDoctorByCodeQuery(string Code) : IRequest<Result<DoctorDto?>>;