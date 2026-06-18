using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Doctor.Commands.DeleteDoctor;
/// <summary>
/// Represents the DeleteDoctorCommand request.
/// </summary>
public sealed record DeleteDoctorCommand(Guid Id) : IRequest<Result<Unit>>;