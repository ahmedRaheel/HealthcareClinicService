using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Patient.Queries.GetPatientsPaged;
/// <summary>
/// Represents the GetPatientsPagedQuery request.
/// </summary>
public sealed record GetPatientsPagedQuery(int PageNumber, int PageSize, string? Search) : IRequest<Result<PagedResult<PatientDto>>>;