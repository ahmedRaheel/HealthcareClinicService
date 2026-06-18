using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Queries.GetInvoiceByCode;
/// <summary>
/// Represents the GetInvoiceByCodeQuery request.
/// </summary>
public sealed record GetInvoiceByCodeQuery(string Code) : IRequest<Result<InvoiceDto?>>;