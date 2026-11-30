using System.Text;
using HospitalApi.Common;
using HospitalApi.Data;
using HospitalApi.DTOs.Auth;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace HospitalApi.Services;

public class AuthService : IAuthService
{
    private readonly HospitalDbContext _context;
    private readonly JwtSettings _jwt;
    private readonly IPasswordHasher<User> _hasher;

    public AuthService(
        HospitalDbContext context,
        IOptions<JwtSettings> jwt,
        IPasswordHasher<User> hasher)
    {
        _context = context;
        _jwt = jwt.Value;
        _hasher = hasher;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (user is null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password)
                == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

        // The token's payload ("claims"): who this is and what role they have
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expires,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
                SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                ["name"] = user.Username,
                ["role"] = user.Role.ToString()
            }
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expires,
            Username = user.Username,
            Role = user.Role.ToString()
        };
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterUserDto dto)
    {
        if (!Enum.TryParse<UserRole>(dto.Role, true, out var role) ||
            !Enum.IsDefined(role))
        {
            throw new ArgumentException(
                "Role must be Admin, Receptionist or Doctor.");
        }

        var usernameTaken = await _context.Users
            .AnyAsync(u => u.Username == dto.Username);

        if (usernameTaken)
            throw new ConflictException("That username is already taken.");

        var user = new User { Username = dto.Username, Role = role };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role.ToString()
        };
    }
}