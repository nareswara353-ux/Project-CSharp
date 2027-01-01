using Application.Common;
using FluentAssertions;

namespace Core.Tests.Application.Common;

public class DateTimeExtensionsTests
{
    [Fact]
    public void ToIso8601_ShouldReturnIsoFormatString()
    {
        var dt = new DateTime(2026, 1, 15, 10, 30, 0, DateTimeKind.Utc);

        var result = dt.ToIso8601();

        result.Should().StartWith("2026-01-15T10:30:00");
        result.Should().Contain("Z");
    }

    [Fact]
    public void ToIso8601_Nullable_ShouldReturnFormattedString_WhenValuePresent()
    {
        DateTime? dt = new DateTime(2026, 1, 15, 10, 30, 0, DateTimeKind.Utc);

        var result = dt.ToIso8601();

        result.Should().NotBeNull();
        result!.Should().StartWith("2026-01-15T10:30:00");
    }

    [Fact]
    public void ToIso8601_Nullable_ShouldReturnNull_WhenValueNull()
    {
        DateTime? dt = null;

        var result = dt.ToIso8601();

        result.Should().BeNull();
    }

    [Fact]
    public void IsExpired_ShouldReturnTrue_ForPastDate()
    {
        var past = DateTime.UtcNow.AddHours(-1);

        past.IsExpired().Should().BeTrue();
    }

    [Fact]
    public void IsExpired_ShouldReturnFalse_ForFutureDate()
    {
        var future = DateTime.UtcNow.AddHours(1);

        future.IsExpired().Should().BeFalse();
    }

    [Fact]
    public void IsInFuture_ShouldReturnTrue_ForFutureDate()
    {
        var future = DateTime.UtcNow.AddHours(1);

        future.IsInFuture().Should().BeTrue();
    }

    [Fact]
    public void IsInFuture_ShouldReturnFalse_ForPastDate()
    {
        var past = DateTime.UtcNow.AddHours(-1);

        past.IsInFuture().Should().BeFalse();
    }

    [Fact]
    public void IsBetween_ShouldReturnTrue_WhenInRange()
    {
        var dt = new DateTime(2026, 6, 15);
        var from = new DateTime(2026, 6, 1);
        var to = new DateTime(2026, 6, 30);

        dt.IsBetween(from, to).Should().BeTrue();
    }

    [Fact]
    public void IsBetween_ShouldReturnTrue_AtBoundaries()
    {
        var from = new DateTime(2026, 6, 1);
        var to = new DateTime(2026, 6, 30);

        from.IsBetween(from, to).Should().BeTrue();
        to.IsBetween(from, to).Should().BeTrue();
    }

    [Fact]
    public void IsBetween_ShouldReturnFalse_WhenOutsideRange()
    {
        var dt = new DateTime(2026, 7, 15);
        var from = new DateTime(2026, 6, 1);
        var to = new DateTime(2026, 6, 30);

        dt.IsBetween(from, to).Should().BeFalse();
    }
}
