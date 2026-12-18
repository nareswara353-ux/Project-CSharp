using Application.Common;
using FluentAssertions;
using Infrastructure.Email;
using Microsoft.Extensions.Logging;
using Moq;

namespace Core.Tests.Infrastructure.Email;

public class NoOpEmailServiceTests
{
    private readonly Mock<ILogger<NoOpEmailService>> _loggerMock = new();
    private readonly NoOpEmailService _service;

    public NoOpEmailServiceTests()
    {
        _service = new NoOpEmailService(_loggerMock.Object);
    }

    [Fact]
    public async Task SendAsync_ShouldCompleteWithoutError()
    {
        var message = new EmailMessage(
            To: "user@example.com",
            Subject: "Test",
            Body: "Body");

        Func<Task> act = async () => await _service.SendAsync(message);

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SendBatchAsync_ShouldCompleteWithoutError()
    {
        var messages = new List<EmailMessage>
        {
            new("a@example.com", "Subject1", "Body1"),
            new("b@example.com", "Subject2", "Body2")
        };

        Func<Task> act = async () => await _service.SendBatchAsync(messages);

        await act.Should().NotThrowAsync();
    }
}
