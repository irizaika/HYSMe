
using AuthApi.Data;
using AuthApi.Models;
using AuthApi.Services;
using AuthApi.Services.Interfaces;
using Contracts.Enums;
using Contracts.Models;
using Microsoft.AspNetCore.Identity;
using Moq;
using AuthApi.UnitTests.Helpers;

namespace AuthApi.UnitTests;

public class AuthServiceRegisterTests
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly Mock<RoleManager<IdentityRole>> _roleManagerMock;
    private readonly Mock<IJwtTokenGenerator> _jwtMock;

    private readonly AuthService _service;

    public AuthServiceRegisterTests()
    {
        _dbContext = RegisterUnitTestHelpers.GetDbContext();

        _userManagerMock = RegisterUnitTestHelpers.MockUserManager();
        _roleManagerMock = RegisterUnitTestHelpers.MockRoleManager();

        _jwtMock = new Mock<IJwtTokenGenerator>();

        _service = new AuthService(
            _dbContext,
            _jwtMock.Object,
            _userManagerMock.Object,
            _roleManagerMock.Object);
    }

    // SUCCESS: User is created and assigned USER role
    [Fact]
    public async Task Register_ShouldSucceed_WhenUserIsValid()
    {
        var request = new RegistrationRequestDto
        {
            Email = "new@test.com",
            Password = "Password123!",
            Name = "Test",
            PhoneNumber = "123456"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<ApplicationUser>(),
                request.Password))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(
                It.IsAny<ApplicationUser>(),
                Role.RoleUser))
            .ReturnsAsync(IdentityResult.Success);

        var result = await _service.Register(request);

        Assert.Null(result);

        _userManagerMock.Verify(x =>
            x.CreateAsync(
                It.Is<ApplicationUser>(u =>
                    u.Email == request.Email &&
                    u.UserName == request.Email &&
                    u.Name == request.Name),
                request.Password),
            Times.Once);

        _userManagerMock.Verify(x =>
            x.AddToRoleAsync(
                It.Is<ApplicationUser>(u => u.Email == request.Email),
                Role.RoleUser),
            Times.Once);
    }

    // EMAIL EXISTS: User should not be created
    [Fact]
    public async Task Register_ShouldFail_WhenEmailAlreadyExists()
    {
        var existingUser = new ApplicationUser
        {
            UserName = "test@test.com",
            Email = "test@test.com"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(existingUser.Email!))
            .ReturnsAsync(existingUser);

        var request = new RegistrationRequestDto
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        var result = await _service.Register(request);

        Assert.NotNull(result);
        Assert.Contains(result, e => e.Field == "Email");

        _userManagerMock.Verify(x =>
            x.CreateAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>()),
            Times.Never);

        _userManagerMock.Verify(x =>
            x.AddToRoleAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>()),
            Times.Never);
    }

    // IDENTITY FAILURE: User creation fails
    [Fact]
    public async Task Register_ShouldReturnErrors_WhenIdentityFails()
    {
        var request = new RegistrationRequestDto
        {
            Email = "new@test.com",
            Password = "weak"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((ApplicationUser?)null);

        var identityErrors = new List<IdentityError>
        {
            new()
            {
                Code = "PasswordTooShort",
                Description = "Password too short"
            }
        };

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<ApplicationUser>(),
                request.Password))
            .ReturnsAsync(IdentityResult.Failed(identityErrors.ToArray()));

        var result = await _service.Register(request);

        Assert.NotNull(result);
        Assert.Contains(result, e => e.Field == "Password");

        _userManagerMock.Verify(x =>
            x.AddToRoleAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>()),
            Times.Never);
    }

    // ROLE ASSIGNMENT FAILURE: User is created, but role assignment fails
    [Fact]
    public async Task Register_ShouldReturnErrors_WhenRoleAssignmentFails()
    {
        var request = new RegistrationRequestDto
        {
            Email = "new@test.com",
            Password = "Password123!",
            Name = "Test"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<ApplicationUser>(),
                request.Password))
            .ReturnsAsync(IdentityResult.Success);

        var roleErrors = new[]
        {
            new IdentityError
            {
                Code = "RoleNotFound",
                Description = "Role does not exist"
            }
        };

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(
                It.IsAny<ApplicationUser>(),
                Role.RoleUser))
            .ReturnsAsync(IdentityResult.Failed(roleErrors));

        var result = await _service.Register(request);

        Assert.NotNull(result);
        Assert.Contains(result, e =>
            e.Field == "Role" &&
            e.Message == "Role does not exist");

        _userManagerMock.Verify(x =>
            x.CreateAsync(
                It.IsAny<ApplicationUser>(),
                request.Password),
            Times.Once);

        _userManagerMock.Verify(x =>
            x.AddToRoleAsync(
                It.IsAny<ApplicationUser>(),
                Role.RoleUser),
            Times.Once);
    }

    // EXCEPTION: User creation throws an exception
    [Fact]
    public async Task Register_ShouldReturnGenericError_WhenExceptionOccurs()
    {
        var request = new RegistrationRequestDto
        {
            Email = "new@test.com",
            Password = "Password123!"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<ApplicationUser>(),
                request.Password))
            .ThrowsAsync(new Exception("DB failure"));

        var result = await _service.Register(request);

        Assert.NotNull(result);
        Assert.Contains(result, e => e.Message == "Error Encountered");
    }
}
