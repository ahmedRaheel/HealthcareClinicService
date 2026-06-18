using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Queries.GetInvoiceByCode;
public sealed class GetInvoiceByCodeQueryHandler : IRequestHandler<GetInvoiceByCodeQuery, Result<InvoiceDto?>>
{
    private readonly IInvoiceQueryRepository _query;
    public GetInvoiceByCodeQueryHandler(IInvoiceQueryRepository query) => _query = query;
    public async Task<Result<InvoiceDto?>> Handle(GetInvoiceByCodeQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByCodeAsync(request.Code, cancellationToken);
        if (value is null)
            return Errors.NotFound<InvoiceDto?>("Invoice with ID {request.Code} was not found.");
        return Result.Success(value, "Invoice retrieved successfully.");
    }
}