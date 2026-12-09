using Application.Common;
using Domain.Entities;
using Domain.Repositories;
using FluentAssertions;
using Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace Core.Tests.Infrastructure.Services;

public class AuditServiceTests
{
    private readonly Mock<IAuditLogRepository> _repo = new();
    private readonly Mock<ILogger<AuditService>> _logger = new();
    private readonly AuditService _service;

    public AuditServiceTests()
    {
        _service = new AuditService(_repo.Object, _logger.Object);
    }

    [Fact]
    public async Task LogAsync_ShouldPersistEntry_WhenRepositorySucceeds()
    {
        var entry = new AuditEntry(
            Action: "CustomerCreated",
            EntityType: "Customer",
            Success: true,
            UserId: Guid.NewGuid(),
            Username: "admin",
            EntityId: "123",
            CorrelationId: "corr-1",
            DurationMs: 42);

        _repo.Setup(r => r.AddAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        await _service.LogAsync(entry);

        _repo.Verify(r => r.AddAsync(
            It.Is<AuditLog>(a =>
                a.Action == "CustomerCreated" &&
                a.EntityType == "Customer" &&
                a.Success == true &&
                a.Username == "admin" &&
                a.CorrelationId == "corr-1" &&
                a.DurationMs == 42),
            It.IsAny<CancellationToken>()),
            Times.Once);

        _repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LogAsync_ShouldNotThrow_WhenRepositoryFails()
    {
        var entry = new AuditEntry(
            Action: "CustomerCreated",
            EntityType: "Customer",
            Success: true);

        _repo.Setup(r => r.AddAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("db error"));

        Func<Task> act = async () => await _service.LogAsync(entry);

        await act.Should().NotThrowAsync();

        _logger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
