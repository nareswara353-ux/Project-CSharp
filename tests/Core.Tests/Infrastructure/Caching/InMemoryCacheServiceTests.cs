using Application.Common;
using FluentAssertions;
using Infrastructure.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace Core.Tests.Infrastructure.Caching;

public class InMemoryCacheServiceTests
{
    private readonly IMemoryCache _memoryCache;
    private readonly InMemoryCacheService _cache;

    public InMemoryCacheServiceTests()
    {
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
        _cache = new InMemoryCacheService(_memoryCache, NullLogger<InMemoryCacheService>.Instance);
    }

    [Fact]
    public async Task SetAndGet_ShouldStoreAndRetrieveValue()
    {
        await _cache.SetAsync("key1", "value1", TimeSpan.FromMinutes(5));
        
        var result = await _cache.GetAsync<string>("key1");
        
        result.Should().Be("value1");
    }

    [Fact]
    public async Task GetAsync_ShouldReturnNull_WhenKeyDoesNotExist()
    {
        var result = await _cache.GetAsync<string>("missing-key");
        result.Should().BeNull();
    }

    [Fact]
    public async Task RemoveAsync_ShouldEvictValue()
    {
        await _cache.SetAsync("key1", "value1", TimeSpan.FromMinutes(5));
        
        await _cache.RemoveAsync("key1");
        
        var result = await _cache.GetAsync<string>("key1");
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetOrSetAsync_ShouldFetchAndCache_WhenKeyMissing()
    {
        var factoryCallCount = 0;
        Func<Task<string>> factory = async () =>
        {
            factoryCallCount++;
            return await Task.FromResult("fresh-value");
        };

        var result = await _cache.GetOrSetAsync("new-key", factory, TimeSpan.FromMinutes(5));

        result.Should().Be("fresh-value");
        factoryCallCount.Should().Be(1);

        // Second call should hit cache
        var cached = await _cache.GetOrSetAsync("new-key", factory, TimeSpan.FromMinutes(5));
        cached.Should().Be("fresh-value");
        factoryCallCount.Should().Be(1); // Still 1
    }
}
