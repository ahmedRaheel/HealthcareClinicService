using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Invoice.Commands.DeleteInvoice;
/// <summary>
/// Represents the DeleteInvoiceCommand request.
/// </summary>
public sealed record DeleteInvoiceCommand(Guid Id) : IRequest<Result<Unit>>;