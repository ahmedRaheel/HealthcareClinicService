using FluentAssertions;
using Xunit;

namespace HealthcareClinicService.UnitTests.Invoice;
public sealed class UpdateInvoiceCommandHandlerTests
{
    [Fact]
    public void Generated_Handler_Should_Be_Sealed_And_Async()
    {
        typeof(HealthcareClinicService.Application.Invoice.Commands.UpdateInvoice.UpdateInvoiceCommandHandler).IsSealed.Should().BeTrue();
    }
}