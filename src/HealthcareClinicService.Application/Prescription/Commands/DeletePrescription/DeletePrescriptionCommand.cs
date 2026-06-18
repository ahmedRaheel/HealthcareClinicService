using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Prescription.Commands.DeletePrescription;
/// <summary>
/// Represents the DeletePrescriptionCommand request.
/// </summary>
public sealed record DeletePrescriptionCommand(Guid Id) : IRequest<Result<Unit>>;