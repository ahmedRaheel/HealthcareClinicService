using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Queries.GetInvoiceById;
public sealed class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, Result<InvoiceDto?>>
{
    private readonly IInvoiceQueryRepository _query;
    public GetInvoiceByIdQueryHandler(IInvoiceQueryRepository query) => _query = query;
    public async Task<Result<InvoiceDto?>> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (value is null)
            return Errors.NotFound<InvoiceDto?>("Invoice with ID {request.Id} was not found.");
        return Result.Success(value, "Invoice retrieved successfully.");
    }
}