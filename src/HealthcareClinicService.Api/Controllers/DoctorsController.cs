using MediatR;
using Microsoft.AspNetCore.Mvc;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Api.Extensions;
using HealthcareClinicService.Application.Doctor.Commands.CreateDoctor;
using HealthcareClinicService.Application.Doctor.Commands.UpdateDoctor;
using HealthcareClinicService.Application.Doctor.Commands.DeleteDoctor;
using HealthcareClinicService.Application.Doctor.Queries.GetDoctorById;
using HealthcareClinicService.Application.Doctor.Queries.GetDoctorByCode;
using HealthcareClinicService.Application.Doctor.Queries.GetDoctorsPaged;
using Asp.Versioning;

namespace HealthcareClinicService.Api.Controllers;
internal static class DoctorApiConstants
{
    public const string BaseRoute = $"api/v{ApiVersion}/doctors";
    public const string ApiVersion = "1.0";
    public const string JsonContentType = "application/json";
    public const string GetByIdRouteName = "GetDoctorById";
    public const string GetByCodeRouteName = "GetDoctorByCode";
}

[ApiController]
[Route(DoctorApiConstants.BaseRoute)]
[ApiVersion(DoctorApiConstants.ApiVersion)]
[Produces(DoctorApiConstants.JsonContentType)]
public sealed class DoctorsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IResult> CreateAsync([FromBody] CreateDoctorCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToCreatedResult(DoctorApiConstants.GetByIdRouteName, new { id = result.Value?.Id });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> UpdateAsync(Guid id, [FromBody] UpdateDoctorCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToHttpResult();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteDoctorCommand(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("{id:guid}", Name = DoctorApiConstants.GetByIdRouteName)]
    [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetDoctorByIdQuery(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("by-code/{code}")]
    [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetDoctorByCodeQuery(code), cancellationToken);
        return result.ToHttpResult();
    }
}