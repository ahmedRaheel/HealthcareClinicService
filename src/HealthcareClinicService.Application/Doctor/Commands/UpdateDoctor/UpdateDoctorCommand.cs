using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Doctor.Commands.UpdateDoctor;
/// <summary>
/// Represents the UpdateDoctorCommand request.
/// </summary>
public sealed record UpdateDoctorCommand(Guid Id, string Name, string Specialization) : IRequest<Result<Unit>>;