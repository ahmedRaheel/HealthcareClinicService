using MediatR;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Queries.GetInvoiceById;
/// <summary>
/// Represents the GetInvoiceByIdQuery request.
/// </summary>
public sealed record GetInvoiceByIdQuery(Guid Id) : IRequest<Result<InvoiceDto?>>;