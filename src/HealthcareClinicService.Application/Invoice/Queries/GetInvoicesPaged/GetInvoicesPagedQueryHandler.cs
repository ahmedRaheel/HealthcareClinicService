using MediatR;
using HealthcareClinicService.Domain.Interfaces.Queries;
using HealthcareClinicService.Domain.Dtos;
using HealthcareClinicService.Domain.Shared;

namespace HealthcareClinicService.Application.Invoice.Queries.GetInvoicesPaged;
public sealed class GetInvoicesPagedQueryHandler : IRequestHandler<GetInvoicesPagedQuery, Result<PagedResult<InvoiceDto>>>
{
    private readonly IInvoiceQueryRepository _query;
    public GetInvoicesPagedQueryHandler(IInvoiceQueryRepository query) => _query = query;
    public async Task<Result<PagedResult<InvoiceDto>>> Handle(GetInvoicesPagedQuery request, CancellationToken cancellationToken)
    {
        var value = await _query.GetPagedAsync(request.PageNumber, request.PageSize, request.Search, cancellationToken);
        return Result.Success(value, "Invoice retrieved successfully.");
    }
}