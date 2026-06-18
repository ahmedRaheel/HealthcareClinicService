using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionByCode;
/// <summary>
/// Represents the GetPrescriptionByCodeQuery request.
/// </summary>
public sealed record GetPrescriptionByCodeQuery(string Code) : IRequest<Result<PrescriptionDto?>>;