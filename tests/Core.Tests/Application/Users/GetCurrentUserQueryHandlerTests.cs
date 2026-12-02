using Application.Users;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Users;

public class GetCurrentUserQueryHandlerTests
{
    private readonly Mock<IUserRepository> _repo = new();
    private readonly GetCurrentUserQueryHandler _handler;
    private readonly User _user;

    public GetCurrentUserQueryHandlerTests()
    {
        _handler = new GetCurrentUserQueryHandler(_repo.Object);
        _user = new User("johndoe", Email.Create("john@example.com"), "hash", "User");
    }

    [Fact]
    public async Task Handle_ShouldReturnCurrentUserDto_WhenUserExists()
    {
        _repo.Setup(r => r.GetByIdAsync(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);

        var result = await _handler.Handle(
            new GetCurrentUserQuery { UserId = _user.Id },
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(_user.Id);
        result.Value.Username.Should().Be("johndoe");
        result.Value.Email.Should().Be("john@example.com");
        result.Value.Role.Should().Be("User");
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(
            new GetCurrentUserQuery { UserId = Guid.NewGuid() },
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }
}
