using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Invoice.Commands.UpdateInvoice;
/// <summary>
/// Represents the UpdateInvoiceCommand request.
/// </summary>
public sealed record UpdateInvoiceCommand(Guid Id, Guid PatientId, decimal Amount) : IRequest<Result<Unit>>;