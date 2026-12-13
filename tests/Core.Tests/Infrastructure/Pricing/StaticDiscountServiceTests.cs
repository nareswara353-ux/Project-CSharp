using FluentAssertions;
using Infrastructure.Pricing;

namespace Core.Tests.Infrastructure.Pricing;

public class StaticDiscountServiceTests
{
    private readonly StaticDiscountService _service = new();

    [Theory]
    [InlineData("WELCOME10")]
    [InlineData("welcome10")]
    [InlineData("  Welcome10  ")]
    public async Task ResolveCodeAsync_ShouldReturnDiscount_WhenCodeValid(string code)
    {
        var result = await _service.ResolveCodeAsync(code);
        
        result.Should().NotBeNull();
        result!.Code.Should().Be("WELCOME10");
    }

    [Fact]
    public async Task ResolveCodeAsync_ShouldReturnSave5Discount()
    {
        var result = await _service.ResolveCodeAsync("SAVE5");
        
        result.Should().NotBeNull();
        result!.Value.Should().Be(5m);
    }

    [Theory]
    [InlineData("UNKNOWN")]
    [InlineData("EXPIRED")]
    public async Task ResolveCodeAsync_ShouldReturnNull_WhenCodeNotFound(string code)
    {
        var result = await _service.ResolveCodeAsync(code);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task ResolveCodeAsync_ShouldReturnNull_WhenCodeEmpty(string? code)
    {
        var result = await _service.ResolveCodeAsync(code!);
        result.Should().BeNull();
    }
}
