using CandidateSearch.API.Data;
using CandidateSearch.API.DTOs;
using CandidateSearch.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CandidateSearch.API.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthService(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<(AuthResponse? Response, string? Error, bool Conflict)>
        Register(RegisterRequest request)
    {
        if (request.Password.Length < 8 ||
            !request.Password.Any(char.IsUpper) ||
            !request.Password.Any(char.IsLower) ||
            !request.Password.Any(char.IsDigit) ||
            !request.Password.Any(c => !char.IsLetterOrDigit(c)))
        {
            return (null,
                "Password must contain at least 8 characters, including uppercase, lowercase, number and special character.",
                false);
        }
        if (request.TenantId == Guid.Empty ||
            !await _db.Tenants.AnyAsync(t => t.Id == request.TenantId))
        {
            return (null, "Invalid tenant.", false);
        }

        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        if (await _db.Users.AnyAsync(
            u => u.NormalizedEmail == normalizedEmail &&
                 u.TenantId == request.TenantId))
        {
            return (null, "Email already registered.", true);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = request.TenantId,
            Email = email,
            NormalizedEmail = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password),
            CreatedAt = DateTimeOffset.UtcNow
        };

        var candidate = new Candidate
        {
            UserId = user.Id,
            TenantId = user.TenantId,
            Name = request.Name,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Education = request.Education,
            Location = request.Location,
            CreatedAt = DateTimeOffset.UtcNow
        };

        user.Candidate = candidate;

        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return (null, "Email already registered.", true);
        }

        return (
            new AuthResponse
            {
                Token = _jwt.GenerateToken(user, candidate.Id),
                ExpiresIn = 3600
            },
            null,
            false
        );
    }

    public async Task<(AuthResponse? Response, string? Error)> Login(
        LoginRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        if (request.TenantId == Guid.Empty ||
            !await _db.Tenants.AnyAsync(t => t.Id == request.TenantId))
        {
            return (null, "Invalid tenant.");
        }
        var user = await _db.Users
            .Include(u => u.Candidate)
            .FirstOrDefaultAsync(
                u => u.NormalizedEmail == normalizedEmail &&
                     u.TenantId == request.TenantId);

        if (user == null ||
            !BCrypt.Net.BCrypt.Verify(
                request.Password, user.PasswordHash))
        {
            return (null, "Invalid email or password.");
        }

        user.Candidate.LastLoginAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync();

        return (
            new AuthResponse
            {
                Token = _jwt.GenerateToken(user, user.Candidate.Id),
                ExpiresIn = 3600
            },
            null
        );
    }
}