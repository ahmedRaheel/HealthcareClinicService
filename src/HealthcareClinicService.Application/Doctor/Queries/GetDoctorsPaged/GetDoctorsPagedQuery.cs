using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Doctor.Queries.GetDoctorsPaged;
/// <summary>
/// Represents the GetDoctorsPagedQuery request.
/// </summary>
public sealed record GetDoctorsPagedQuery(int PageNumber, int PageSize, string? Search) : IRequest<Result<PagedResult<DoctorDto>>>;