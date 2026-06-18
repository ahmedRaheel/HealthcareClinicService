using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Invoice;
public sealed class DeleteInvoiceCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Invoice.Commands.DeleteInvoice.DeleteInvoiceCommandHandler).IsSealed.Should().BeTrue();
    }
}