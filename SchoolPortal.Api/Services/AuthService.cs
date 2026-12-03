using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Data;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Exceptions;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Services;

public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest? request);
    Task<AuthResponse> LoginAsync(LoginRequest? request);
}

/// <summary>Business logic for registration and login.</summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository users, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest? request)
    {
        if (request is null)
            throw new BadRequestException("Registration data is required.");

        var name = request.Name?.Trim() ?? string.Empty;
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;

        if (name.Length < 2)
            throw new BadRequestException("Name must be at least 2 characters.");
        if (!new EmailAddressAttribute().IsValid(email) || email.Length == 0)
            throw new BadRequestException("A valid email is required.");
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
            throw new BadRequestException("Password must be at least 6 characters.");
        if (!Roles.IsValid(request.Designation))
            throw new BadRequestException("Designation must be 'Student' or 'Teacher'.");
        if (request.DateOfBirth is null)
            throw new BadRequestException("Date of birth is required.");

        var dateOfBirth = request.DateOfBirth.Value.Date;
        if (dateOfBirth >= DateTime.Today)
            throw new BadRequestException("Date of birth must be in the past.");
        if (dateOfBirth < DateTime.Today.AddYears(-120))
            throw new BadRequestException("Date of birth is not valid.");

        try
        {
            if (await _users.GetByEmailAsync(email) is not null)
                throw new ConflictException("An account with this email already exists.");

            var user = new User
            {
                Name = name,
                DateOfBirth = dateOfBirth,
                Designation = request.Designation,
                Email = email,
                PasswordHash = _passwordHasher.Hash(request.Password)   // never store the plain password
            };

            user.Id = await _users.CreateAsync(user);

            return new UserResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Designation = user.Designation,
                DateOfBirth = user.DateOfBirth
            };
        }
        catch (SqlException ex)
        {
            throw new DataAccessException("Could not create the account because of a database error.", ex);
        }
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest? request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            throw new BadRequestException("Email and password are required.");

        User? user;
        try
        {
            user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
        }
        catch (SqlException ex)
        {
            throw new DataAccessException("Could not log in because of a database error.", ex);
        }

        // Same message for "no such email" and "wrong password", so attackers can't guess emails.
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        var (token, expiresAt) = _tokenService.CreateToken(user);

        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Designation
        };
    }
}
