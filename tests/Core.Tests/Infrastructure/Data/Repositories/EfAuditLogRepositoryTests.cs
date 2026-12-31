using Domain.Entities;
using Domain.Repositories;
using FluentAssertions;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Core.Tests.Infrastructure.Data.Repositories;

public class EfAuditLogRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IAuditLogRepository _repository;

    public EfAuditLogRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new EfAuditLogRepository(_context);
    }

    private async Task<AuditLog> CreateLogAsync(
        Guid? userId = null,
        string entityType = "Customer",
        string? entityId = null,
        string action = "TestAction")
    {
        var log = new AuditLog(
            action: action,
            entityType: entityType,
            success: true,
            userId: userId,
            username: userId.HasValue ? "user" : null,
            entityId: entityId);

        await _repository.AddAsync(log);
        await _repository.SaveChangesAsync();
        return log;
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnOnlyLogsForThatUser()
    {
        var userId = Guid.NewGuid();
        await CreateLogAsync(userId);
        await CreateLogAsync(userId);
        await CreateLogAsync(Guid.NewGuid()); // different user

        var logs = await _repository.GetByUserIdAsync(userId);

        logs.Should().HaveCount(2);
        logs.Should().OnlyContain(l => l.UserId == userId);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldRespectTakeLimit()
    {
        var userId = Guid.NewGuid();
        for (var i = 0; i < 5; i++) await CreateLogAsync(userId);

        var logs = await _repository.GetByUserIdAsync(userId, take: 3);

        logs.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetByEntityAsync_ShouldFilterByEntityType()
    {
        await CreateLogAsync(entityType: "Customer");
        await CreateLogAsync(entityType: "Customer");
        await CreateLogAsync(entityType: "Order");

        var logs = await _repository.GetByEntityAsync("Customer");

        logs.Should().HaveCount(2);
        logs.Should().OnlyContain(l => l.EntityType == "Customer");
    }

    [Fact]
    public async Task GetByEntityAsync_ShouldFilterByEntityId_WhenProvided()
    {
        var entityId = Guid.NewGuid().ToString();
        await CreateLogAsync(entityType: "Customer", entityId: entityId);
        await CreateLogAsync(entityType: "Customer", entityId: Guid.NewGuid().ToString());

        var logs = await _repository.GetByEntityAsync("Customer", entityId);

        logs.Should().HaveCount(1);
        logs.First().EntityId.Should().Be(entityId);
    }

    [Fact]
    public async Task GetRecentAsync_ShouldReturnLogsInDescendingOrder()
    {
        var log1 = await CreateLogAsync(action: "First");
        await Task.Delay(10);
        var log2 = await CreateLogAsync(action: "Second");
        await Task.Delay(10);
        var log3 = await CreateLogAsync(action: "Third");

        var logs = await _repository.GetRecentAsync();

        logs.Should().HaveCount(3);
        logs[0].Action.Should().Be("Third");
        logs[1].Action.Should().Be("Second");
        logs[2].Action.Should().Be("First");
    }

    [Fact]
    public async Task GetRecentAsync_ShouldRespectTakeLimit()
    {
        for (var i = 0; i < 10; i++) await CreateLogAsync();

        var logs = await _repository.GetRecentAsync(take: 5);

        logs.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetByDateRangeAsync_ShouldReturnLogsInRange()
    {
        var log1 = await CreateLogAsync(action: "InRange1");
        var log2 = await CreateLogAsync(action: "InRange2");

        var from = DateTime.UtcNow.AddMinutes(-1);
        var to = DateTime.UtcNow.AddMinutes(1);

        var logs = await _repository.GetByDateRangeAsync(from, to);

        logs.Should().HaveCount(2);
        logs.Should().Contain(l => l.Id == log1.Id);
        logs.Should().Contain(l => l.Id == log2.Id);
    }

    [Fact]
    public async Task GetByDateRangeAsync_ShouldReturnEmpty_WhenNoLogsInRange()
    {
        await CreateLogAsync();

        var logs = await _repository.GetByDateRangeAsync(
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(2));

        logs.Should().BeEmpty();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
