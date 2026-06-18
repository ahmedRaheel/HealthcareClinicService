using MediatR;
using HealthcareClinicService.Domain.Interfaces.Commands;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Entities;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Prescription.Commands.CreatePrescription;
public sealed class CreatePrescriptionCommandHandler : IRequestHandler<CreatePrescriptionCommand, Result<PrescriptionDto>>
{
    private readonly IPrescriptionCommandRepository _commands;
    private readonly IPrescriptionQueryRepository _query;
    public CreatePrescriptionCommandHandler(IPrescriptionCommandRepository commands, IPrescriptionQueryRepository query)
    {
        _commands = commands;
        _query = query;
    }

    public async Task<Result<PrescriptionDto>> Handle(CreatePrescriptionCommand request, CancellationToken cancellationToken)
    {
        var entity = PrescriptionEntity.Create(request.AppointmentId, request.Notes);
        await _commands.InsertAsync(entity, cancellationToken);
        var response = new PrescriptionDto(entity.Id, entity.AppointmentId, entity.Notes);
        return Result.Success(response, "Prescription successfully created.");
    }
}