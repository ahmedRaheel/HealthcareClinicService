using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Queries.GetPatientById;
/// <summary>
/// Represents the GetPatientByIdQuery request.
/// </summary>
public sealed record GetPatientByIdQuery(Guid Id) : IRequest<Result<PatientDto?>>;