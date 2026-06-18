using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Patient.Commands.DeletePatient;
/// <summary>
/// Represents the DeletePatientCommand request.
/// </summary>
public sealed record DeletePatientCommand(Guid Id) : IRequest<Result<Unit>>;