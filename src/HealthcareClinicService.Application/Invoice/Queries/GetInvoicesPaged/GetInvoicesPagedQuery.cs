using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Queries.GetInvoicesPaged;
/// <summary>
/// Represents the GetInvoicesPagedQuery request.
/// </summary>
public sealed record GetInvoicesPagedQuery(int PageNumber, int PageSize, string? Search) : IRequest<Result<PagedResult<InvoiceDto>>>;