using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionById;
/// <summary>
/// Represents the GetPrescriptionByIdQuery request.
/// </summary>
public sealed record GetPrescriptionByIdQuery(Guid Id) : IRequest<Result<PrescriptionDto?>>;