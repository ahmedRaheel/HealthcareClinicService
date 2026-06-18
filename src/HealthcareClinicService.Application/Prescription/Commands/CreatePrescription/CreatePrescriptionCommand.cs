using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Prescription.Commands.CreatePrescription;
/// <summary>
/// Represents the CreatePrescriptionCommand request.
/// </summary>
public sealed record CreatePrescriptionCommand(Guid AppointmentId, string Notes) : IRequest<Result<PrescriptionDto>>;