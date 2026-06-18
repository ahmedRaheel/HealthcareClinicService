using MediatR;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Domain.Dtos;

namespace HealthcareClinicService.Application.Doctor.Commands.CreateDoctor;
/// <summary>
/// Represents the CreateDoctorCommand request.
/// </summary>
public sealed record CreateDoctorCommand(string Name, string Specialization) : IRequest<Result<DoctorDto>>;