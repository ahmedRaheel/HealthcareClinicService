using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Invoice.Commands.CreateInvoice;
/// <summary>
/// Represents the CreateInvoiceCommand request.
/// </summary>
public sealed record CreateInvoiceCommand(Guid PatientId, decimal Amount) : IRequest<Result<InvoiceDto>>;