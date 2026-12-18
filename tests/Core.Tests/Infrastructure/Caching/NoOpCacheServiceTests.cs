using FluentAssertions;
using Infrastructure.Caching;

namespace Core.Tests.Infrastructure.Caching;

public class NoOpCacheServiceTests
{
    private readonly NoOpCacheService _cache = new();

    [Fact]
    public async Task GetAsync_ShouldAlwaysReturnNull()
    {
        await _cache.SetAsync("key", "value", TimeSpan.FromMinutes(5));

        var result = await _cache.GetAsync<string>("key");

        result.Should().BeNull();
    }

    [Fact]
    public async Task RemoveAsync_ShouldCompleteWithoutError()
    {
        Func<Task> act = async () => await _cache.RemoveAsync("any-key");
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task GetOrSetAsync_ShouldAlwaysCallFactory()
    {
        var factoryCalls = 0;
        Func<Task<string>> factory = () =>
        {
            factoryCalls++;
            return Task.FromResult("fresh");
        };

        await _cache.GetOrSetAsync("key", factory);
        await _cache.GetOrSetAsync("key", factory);

        factoryCalls.Should().Be(2); // No caching happens
    }
}
