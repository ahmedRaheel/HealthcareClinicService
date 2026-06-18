using MediatR;
using Microsoft.AspNetCore.Mvc;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Api.Extensions;
using HealthcareClinicService.Application.Prescription.Commands.CreatePrescription;
using HealthcareClinicService.Application.Prescription.Commands.UpdatePrescription;
using HealthcareClinicService.Application.Prescription.Commands.DeletePrescription;
using HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionById;
using HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionByCode;
using HealthcareClinicService.Application.Prescription.Queries.GetPrescriptionsPaged;
using Asp.Versioning;

namespace HealthcareClinicService.Api.Controllers;
internal static class PrescriptionApiConstants
{
    public const string BaseRoute = $"api/v{ApiVersion}/prescriptions";
    public const string ApiVersion = "1.0";
    public const string JsonContentType = "application/json";
    public const string GetByIdRouteName = "GetPrescriptionById";
    public const string GetByCodeRouteName = "GetPrescriptionByCode";
}

[ApiController]
[Route(PrescriptionApiConstants.BaseRoute)]
[ApiVersion(PrescriptionApiConstants.ApiVersion)]
[Produces(PrescriptionApiConstants.JsonContentType)]
public sealed class PrescriptionsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(PrescriptionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IResult> CreateAsync([FromBody] CreatePrescriptionCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToCreatedResult(PrescriptionApiConstants.GetByIdRouteName, new { id = result.Value?.Id });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(PrescriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> UpdateAsync(Guid id, [FromBody] UpdatePrescriptionCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToHttpResult();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeletePrescriptionCommand(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("{id:guid}", Name = PrescriptionApiConstants.GetByIdRouteName)]
    [ProducesResponseType(typeof(PrescriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPrescriptionByIdQuery(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("by-code/{code}")]
    [ProducesResponseType(typeof(PrescriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPrescriptionByCodeQuery(code), cancellationToken);
        return result.ToHttpResult();
    }
}