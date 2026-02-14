using UnitTestingPOC;
using UnitTestingPOC.Models;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Testing concrete implementations (in-memory repository)
/// </summary>
public class UserRepositoryTests
{
    private readonly UserRepository _sut = new();

    [Fact]
    public async Task GetByIdAsync_WhenUserDoesNotExist_ReturnsNull()
    {
        var result = await _sut.GetByIdAsync(1);
        result.Should().BeNull();
    }

    [Fact]
    public async Task AddAsync_ThenGetByIdAsync_ReturnsAddedUser()
    {
        var user = new User { Id = 1, Name = "John", Email = "john@test.com", IsActive = true };
        await _sut.AddAsync(user);

        var result = await _sut.GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Name.Should().Be("John");
        result.Email.Should().Be("john@test.com");
    }

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyEnumerable()
    {
        var result = await _sut.GetAllAsync();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_WhenUsersExist_ReturnsAllUsers()
    {
        await _sut.AddAsync(new User { Id = 1, Name = "A", Email = "a@a.com" });
        await _sut.AddAsync(new User { Id = 2, Name = "B", Email = "b@b.com" });

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(2);
    }
}
