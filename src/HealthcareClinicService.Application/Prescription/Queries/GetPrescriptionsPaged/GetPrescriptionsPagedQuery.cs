using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionsPaged;
/// <summary>
/// Represents the GetPrescriptionsPagedQuery request.
/// </summary>
public sealed record GetPrescriptionsPagedQuery(int PageNumber, int PageSize, string? Search) : IRequest<Result<PagedResult<PrescriptionDto>>>;