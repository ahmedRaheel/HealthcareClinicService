using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Prescription.Commands.UpdatePrescription;
/// <summary>
/// Represents the UpdatePrescriptionCommand request.
/// </summary>
public sealed record UpdatePrescriptionCommand(Guid Id, Guid AppointmentId, string Notes) : IRequest<Result<Unit>>;