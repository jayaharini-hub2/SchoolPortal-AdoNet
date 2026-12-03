using Moq;
using SchoolPortal.Api.Data;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Exceptions;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Services;
using SchoolPortal.Api.Tests.Helpers;

namespace SchoolPortal.Api.Tests.Services;

/// <summary>Unit tests for registration and login. Repository, hasher and token service are mocked.</summary>
public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IPasswordHasher> _hasherMock = new();
    private readonly Mock<ITokenService> _tokenMock = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(_userRepoMock.Object, _hasherMock.Object, _tokenMock.Object);
    }

    private static RegisterRequest ValidRegistration(string designation = Roles.Student) => new()
    {
        Name = "Sam Student",
        DateOfBirth = new DateTime(2004, 5, 1),
        Designation = designation,
        Email = "Sam@Test.com",
        Password = "secret1"
    };

    // ================= REGISTER =================

    [Fact]
    public async Task RegisterAsync_ValidRequest_StoresHashedPassword_NotPlainText()
    {
        // Arrange
        _userRepoMock.Setup(r => r.GetByEmailAsync("sam@test.com")).ReturnsAsync((User?)null);
        _hasherMock.Setup(h => h.Hash("secret1")).Returns("HASHED-VALUE");
        _userRepoMock.Setup(r => r.CreateAsync(It.IsAny<User>())).ReturnsAsync(7);

        // Act
        var result = await _service.RegisterAsync(ValidRegistration());

        // Assert
        Assert.Equal(7, result.Id);
        Assert.Equal("sam@test.com", result.Email);   // email is normalized to lower case
        _userRepoMock.Verify(r => r.CreateAsync(It.Is<User>(u =>
            u.PasswordHash == "HASHED-VALUE" && u.PasswordHash != "secret1" && u.Designation == Roles.Student)),
            Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsConflict()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync("sam@test.com"))
            .ReturnsAsync(new User { Id = 1, Email = "sam@test.com" });

        await Assert.ThrowsAsync<ConflictException>(() => _service.RegisterAsync(ValidRegistration()));

        _userRepoMock.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Never);
    }

    [Theory]
    [InlineData("Admin")]
    [InlineData("")]
    [InlineData("teacher")]   // case matters: must be exactly "Teacher"
    public async Task RegisterAsync_InvalidDesignation_ThrowsBadRequest(string designation)
    {
        await Assert.ThrowsAsync<BadRequestException>(() => _service.RegisterAsync(ValidRegistration(designation)));
    }

    [Fact]
    public async Task RegisterAsync_FutureDateOfBirth_ThrowsBadRequest()
    {
        var request = ValidRegistration();
        request.DateOfBirth = DateTime.Today.AddDays(1);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.RegisterAsync(request));
    }

    [Fact]
    public async Task RegisterAsync_NullRequest_ThrowsBadRequest()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => _service.RegisterAsync(null));
    }

    // ================= LOGIN =================

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsTokenAndRole()
    {
        var teacher = new User { Id = 3, Name = "Tina", Email = "tina@test.com", Designation = Roles.Teacher, PasswordHash = "HASH" };
        _userRepoMock.Setup(r => r.GetByEmailAsync("tina@test.com")).ReturnsAsync(teacher);
        _hasherMock.Setup(h => h.Verify("secret1", "HASH")).Returns(true);
        _tokenMock.Setup(t => t.CreateToken(teacher)).Returns(("jwt-token", DateTime.UtcNow.AddHours(1)));

        var result = await _service.LoginAsync(new LoginRequest { Email = "tina@test.com", Password = "secret1" });

        Assert.Equal("jwt-token", result.Token);
        Assert.Equal(Roles.Teacher, result.Role);
        Assert.Equal(3, result.UserId);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsUnauthorized()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync("tina@test.com"))
            .ReturnsAsync(new User { Email = "tina@test.com", PasswordHash = "HASH" });
        _hasherMock.Setup(h => h.Verify("wrong", "HASH")).Returns(false);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _service.LoginAsync(new LoginRequest { Email = "tina@test.com", Password = "wrong" }));

        _tokenMock.Verify(t => t.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsUnauthorized()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _service.LoginAsync(new LoginRequest { Email = "nobody@test.com", Password = "secret1" }));
    }

    [Fact]
    public async Task LoginAsync_WhenDatabaseFails_ThrowsDataAccessException()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ThrowsAsync(SqlExceptionFactory.Create());

        await Assert.ThrowsAsync<DataAccessException>(() =>
            _service.LoginAsync(new LoginRequest { Email = "tina@test.com", Password = "secret1" }));
    }
}
