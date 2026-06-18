using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Patient.Commands.CreatePatient;
/// <summary>
/// Represents the CreatePatientCommand request.
/// </summary>
public sealed record CreatePatientCommand(string Name, string PhoneNumber) : IRequest<Result<PatientDto>>;