using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Patient.Commands.UpdatePatient;
/// <summary>
/// Represents the UpdatePatientCommand request.
/// </summary>
public sealed record UpdatePatientCommand(Guid Id, string Name, string PhoneNumber) : IRequest<Result<Unit>>;