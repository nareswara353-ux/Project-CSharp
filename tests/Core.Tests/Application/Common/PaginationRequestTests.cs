using Application.Common;
using FluentAssertions;

namespace Core.Tests.Application.Common;

public class PaginationRequestTests
{
    [Fact]
    public void DefaultValues_ShouldBePage1Size10()
    {
        var p = new PaginationRequest();

        p.PageNumber.Should().Be(1);
        p.PageSize.Should().Be(10);
        p.Skip.Should().Be(0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void PageNumber_ShouldClampToOne_WhenBelowMinimum(int value)
    {
        var p = new PaginationRequest { PageNumber = value };

        p.PageNumber.Should().Be(1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void PageSize_ShouldClampToDefault_WhenBelowOne(int value)
    {
        var p = new PaginationRequest { PageSize = value };

        p.PageSize.Should().Be(10);
    }

    [Fact]
    public void PageSize_ShouldClampToMax100_WhenTooLarge()
    {
        var p = new PaginationRequest { PageSize = 500 };

        p.PageSize.Should().Be(100);
    }

    [Theory]
    [InlineData(1, 10, 0)]
    [InlineData(2, 10, 10)]
    [InlineData(3, 20, 40)]
    [InlineData(5, 25, 100)]
    public void Skip_ShouldCalculateCorrectly(int pageNumber, int pageSize, int expectedSkip)
    {
        var p = new PaginationRequest { PageNumber = pageNumber, PageSize = pageSize };

        p.Skip.Should().Be(expectedSkip);
    }
}

public class PagedResultTests
{
    private static PagedResult<string> CreateResult(
        int itemCount, int pageNumber, int pageSize, int totalCount)
    {
        var items = Enumerable.Range(1, itemCount).Select(i => $"item-{i}").ToList();
        return new PagedResult<string>(items, pageNumber, pageSize, totalCount);
    }

    [Fact]
    public void Constructor_ShouldSetAllProperties()
    {
        var result = CreateResult(10, 1, 10, 100);

        result.Items.Should().HaveCount(10);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(100);
    }

    [Theory]
    [InlineData(100, 10, 10)]
    [InlineData(95, 10, 10)]
    [InlineData(91, 10, 10)]
    [InlineData(90, 10, 9)]
    [InlineData(1, 10, 1)]
    [InlineData(0, 10, 0)]
    public void TotalPages_ShouldCeilTotalCountDividedByPageSize(int totalCount, int pageSize, int expectedPages)
    {
        var result = CreateResult(0, 1, pageSize, totalCount);

        result.TotalPages.Should().Be(expectedPages);
    }

    [Fact]
    public void HasPrevious_ShouldBeFalse_OnFirstPage()
    {
        var result = CreateResult(10, 1, 10, 100);
        result.HasPrevious.Should().BeFalse();
    }

    [Fact]
    public void HasPrevious_ShouldBeTrue_OnSubsequentPages()
    {
        var result = CreateResult(10, 2, 10, 100);
        result.HasPrevious.Should().BeTrue();
    }

    [Fact]
    public void HasNext_ShouldBeFalse_OnLastPage()
    {
        var result = CreateResult(10, 10, 10, 100);
        result.HasNext.Should().BeFalse();
    }

    [Fact]
    public void HasNext_ShouldBeTrue_WhenMorePagesExist()
    {
        var result = CreateResult(10, 5, 10, 100);
        result.HasNext.Should().BeTrue();
    }
}
