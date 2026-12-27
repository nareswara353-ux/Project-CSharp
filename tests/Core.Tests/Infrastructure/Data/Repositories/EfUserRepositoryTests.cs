using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Core.Tests.Infrastructure.Data.Repositories;

public class EfUserRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IUserRepository _repository;

    public EfUserRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new EfUserRepository(_context);
    }

    private async Task<User> CreateUserAsync(string username, string email)
    {
        var user = new User(
            username,
            Email.Create(email),
            "hashed-password",
            "User");

        await _repository.AddAsync(user);
        await _repository.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task GetByUsernameAsync_ShouldReturnUser_WhenExists()
    {
        var user = await CreateUserAsync("johndoe", "john@example.com");

        var found = await _repository.GetByUsernameAsync("johndoe");

        found.Should().NotBeNull();
        found!.Id.Should().Be(user.Id);
        found.Username.Should().Be("johndoe");
    }

    [Fact]
    public async Task GetByUsernameAsync_ShouldBeCaseInsensitive()
    {
        await CreateUserAsync("johndoe", "john@example.com");

        var found = await _repository.GetByUsernameAsync("JOHNDOE");

        found.Should().NotBeNull();
        found!.Username.Should().Be("johndoe");
    }

    [Fact]
    public async Task GetByUsernameAsync_ShouldReturnNull_WhenNotFound()
    {
        var found = await _repository.GetByUsernameAsync("ghost");

        found.Should().BeNull();
    }

    [Fact]
    public async Task GetByEmailAsync_ShouldReturnUser_WhenExists()
    {
        var user = await CreateUserAsync("johndoe", "john@example.com");

        var found = await _repository.GetByEmailAsync("john@example.com");

        found.Should().NotBeNull();
        found!.Id.Should().Be(user.Id);
        found.Email.Value.Should().Be("john@example.com");
    }

    [Fact]
    public async Task GetByEmailAsync_ShouldBeCaseInsensitive()
    {
        await CreateUserAsync("johndoe", "john@example.com");

        var found = await _repository.GetByEmailAsync("JOHN@EXAMPLE.COM");

        found.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByEmailAsync_ShouldReturnNull_WhenNotFound()
    {
        var found = await _repository.GetByEmailAsync("ghost@example.com");

        found.Should().BeNull();
    }

    [Fact]
    public async Task UsernameExistsAsync_ShouldReturnTrue_WhenExists()
    {
        await CreateUserAsync("johndoe", "john@example.com");

        var exists = await _repository.UsernameExistsAsync("johndoe");

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task UsernameExistsAsync_ShouldBeCaseInsensitive()
    {
        await CreateUserAsync("johndoe", "john@example.com");

        var exists = await _repository.UsernameExistsAsync("JOHNDOE");

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task UsernameExistsAsync_ShouldReturnFalse_WhenNotFound()
    {
        var exists = await _repository.UsernameExistsAsync("ghost");

        exists.Should().BeFalse();
    }

    [Fact]
    public async Task EmailExistsAsync_ShouldReturnTrue_WhenExists()
    {
        await CreateUserAsync("johndoe", "john@example.com");

        var exists = await _repository.EmailExistsAsync("john@example.com");

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task EmailExistsAsync_ShouldReturnFalse_WhenNotFound()
    {
        var exists = await _repository.EmailExistsAsync("ghost@example.com");

        exists.Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
