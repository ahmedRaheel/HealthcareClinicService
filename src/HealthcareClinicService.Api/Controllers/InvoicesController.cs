using MediatR;
using Microsoft.AspNetCore.Mvc;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;
using HealthcareClinicService.Api.Extensions;
using HealthcareClinicService.Application.Invoice.Commands.CreateInvoice;
using HealthcareClinicService.Application.Invoice.Commands.UpdateInvoice;
using HealthcareClinicService.Application.Invoice.Commands.DeleteInvoice;
using HealthcareClinicService.Application.Invoice.Queries.GetInvoiceById;
using HealthcareClinicService.Application.Invoice.Queries.GetInvoiceByCode;
using HealthcareClinicService.Application.Invoice.Queries.GetInvoicesPaged;
using Asp.Versioning;

namespace HealthcareClinicService.Api.Controllers;
internal static class InvoiceApiConstants
{
    public const string BaseRoute = $"api/v{ApiVersion}/invoices";
    public const string ApiVersion = "1.0";
    public const string JsonContentType = "application/json";
    public const string GetByIdRouteName = "GetInvoiceById";
    public const string GetByCodeRouteName = "GetInvoiceByCode";
}

[ApiController]
[Route(InvoiceApiConstants.BaseRoute)]
[ApiVersion(InvoiceApiConstants.ApiVersion)]
[Produces(InvoiceApiConstants.JsonContentType)]
public sealed class InvoicesController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IResult> CreateAsync([FromBody] CreateInvoiceCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToCreatedResult(InvoiceApiConstants.GetByIdRouteName, new { id = result.Value?.Id });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> UpdateAsync(Guid id, [FromBody] UpdateInvoiceCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToHttpResult();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteInvoiceCommand(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("{id:guid}", Name = InvoiceApiConstants.GetByIdRouteName)]
    [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetInvoiceByIdQuery(id), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpGet("by-code/{code}")]
    [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetInvoiceByCodeQuery(code), cancellationToken);
        return result.ToHttpResult();
    }
}