using MediatR;
using Microsoft.AspNetCore.Mvc;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Api.Extensions;
using HealthcareClinicService.Application.Patient.Commands.CreatePatient;
using HealthcareClinicService.Application.Patient.Commands.UpdatePatient;
using HealthcareClinicService.Application.Patient.Commands.DeletePatient;
using HealthcareClinicService.Application.Patient.Queries.GetPatientById;
using HealthcareClinicService.Application.Patient.Queries.GetPatientByCode;
using HealthcareClinicService.Application.Patient.Queries.GetPatientsPaged;
using Asp.Versioning;

namespace HealthcareClinicService.Api.Controllers;
internal static class PatientApiConstants
{
    public const string BaseRoute = $"api/v{ApiVersion}/patients";
    public const string ApiVersion = "1.0";
    public const string JsonContentType = "application/json";
    public const string GetByIdRouteName = "GetPatientById";
    public const string GetByCodeRouteName = "GetPatientByCode";
}

[ApiController]
[Route(PatientApiConstants.BaseRoute)]
[ApiVersion(PatientApiConstants.ApiVersion)]
[Produces(PatientApiConstants.JsonContentType)]
public sealed class PatientsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IResult> CreateAsync([FromBody] CreatePatientCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToCreatedResult(PatientApiConstants.GetByIdRouteName, new { id = result.Value?.Id });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> UpdateAsync(Guid id, [FromBody] UpdatePatientCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToHttpResult();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeletePatientCommand(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("{id:guid}", Name = PatientApiConstants.GetByIdRouteName)]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPatientByIdQuery(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("by-code/{code}")]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPatientByCodeQuery(code), cancellationToken);
        return result.ToHttpResult();
    }
}