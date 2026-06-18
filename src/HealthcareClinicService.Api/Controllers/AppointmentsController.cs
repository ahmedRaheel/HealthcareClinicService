using MediatR;
using Microsoft.AspNetCore.Mvc;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Api.Extensions;
using HealthcareClinicService.Application.Appointment.Commands.CreateAppointment;
using HealthcareClinicService.Application.Appointment.Commands.UpdateAppointment;
using HealthcareClinicService.Application.Appointment.Commands.DeleteAppointment;
using HealthcareClinicService.Application.Appointment.Queries.GetAppointmentById;
using HealthcareClinicService.Application.Appointment.Queries.GetAppointmentsPaged;
using Asp.Versioning;

namespace HealthcareClinicService.Api.Controllers;
internal static class AppointmentApiConstants
{
    public const string BaseRoute = $"api/v{ApiVersion}/appointments";
    public const string ApiVersion = "1.0";
    public const string JsonContentType = "application/json";
    public const string GetByIdRouteName = "GetAppointmentById";
}

[ApiController]
[Route(AppointmentApiConstants.BaseRoute)]
[ApiVersion(AppointmentApiConstants.ApiVersion)]
[Produces(AppointmentApiConstants.JsonContentType)]
public sealed class AppointmentsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IResult> CreateAsync([FromBody] CreateAppointmentCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToCreatedResult(AppointmentApiConstants.GetByIdRouteName, new { id = result.Value?.Id });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> UpdateAsync(Guid id, [FromBody] UpdateAppointmentCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToHttpResult();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteAppointmentCommand(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("{id:guid}", Name = AppointmentApiConstants.GetByIdRouteName)]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAppointmentByIdQuery(id), cancellationToken);
        return result.ToHttpResult();
    }
}