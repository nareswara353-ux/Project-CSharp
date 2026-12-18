using Application.Common;
using FluentAssertions;
using Infrastructure.Email;

namespace Core.Tests.Infrastructure.Email;

public class SimpleEmailTemplateRendererTests
{
    private readonly SimpleEmailTemplateRenderer _renderer = new();

    [Fact]
    public async Task RenderAsync_ShouldReplacePlaceholders_WelcomeCustomer()
    {
        var model = new { FullName = "John Doe", Email = "john@example.com" };

        var result = await _renderer.RenderAsync(EmailTemplateNames.WelcomeCustomer, model);

        result.Should().Contain("John Doe");
        result.Should().Contain("john@example.com");
        result.Should().NotContain("{{FullName}}");
        result.Should().NotContain("{{Email}}");
    }

    [Fact]
    public async Task RenderAsync_ShouldReplacePlaceholders_OrderCreated()
    {
        var model = new { OrderId = "ORD-123", TotalAmount = 100m, Currency = "USD" };

        var result = await _renderer.RenderAsync(EmailTemplateNames.OrderCreated, model);

        result.Should().Contain("ORD-123");
        result.Should().Contain("100");
        result.Should().Contain("USD");
        result.Should().NotContain("{{OrderId}}");
    }

    [Fact]
    public async Task RenderAsync_ShouldReplacePlaceholders_StockLowAlert()
    {
        var model = new { ProductName = "Widget", Sku = "PRD-001", Stock = 5 };

        var result = await _renderer.RenderAsync(EmailTemplateNames.StockLowAlert, model);

        result.Should().Contain("Widget");
        result.Should().Contain("PRD-001");
        result.Should().Contain("5");
    }

    [Fact]
    public async Task RenderAsync_ShouldThrow_WhenTemplateUnknown()
    {
        Func<Task> act = async () => await _renderer.RenderAsync("UnknownTemplate", new { });

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Unknown template*");
    }

    [Fact]
    public async Task RenderAsync_ShouldThrow_WhenTemplateNameEmpty()
    {
        Func<Task> act = async () => await _renderer.RenderAsync("", new { });

        await act.Should().ThrowAsync<ArgumentException>();
    }
}
