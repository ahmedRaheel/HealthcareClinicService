using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Queries.GetPatientByCode;
/// <summary>
/// Represents the GetPatientByCodeQuery request.
/// </summary>
public sealed record GetPatientByCodeQuery(string Code) : IRequest<Result<PatientDto?>>;