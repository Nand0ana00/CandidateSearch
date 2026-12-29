using CandidateSearch.API.Data;
using CandidateSearch.API.DTOs;
using CandidateSearch.API.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CandidateSearch.Tests;

public class AuthServiceTests
{
    private static readonly Guid TenantOne =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid TenantTwo =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    private const string ValidPassword = "StrongPass@123";

    private static async Task<(SqliteConnection Connection,
        AppDbContext Db, AuthService Service)> CreateTestEnvironment()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new AppDbContext(options);

        await db.Database.EnsureCreatedAsync();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] =
                    "ThisIsATestSecretKeyWithMoreThanThirtyTwoCharacters!",
                ["Jwt:Issuer"] = "CandidateSearchAPI",
                ["Jwt:Audience"] = "CandidateSearchClient"
            })
            .Build();

        var jwt = new JwtService(configuration);
        var service = new AuthService(db, jwt);

        return (connection, db, service);
    }

    private static RegisterRequest Registration(
        string email,
        Guid tenantId)
    {
        return new RegisterRequest
        {
            TenantId = tenantId,
            Email = email,
            Password = ValidPassword,
            Name = "Test Candidate",
            DateOfBirth = new DateOnly(2002, 5, 15),
            Gender = "Female",
            Education = "Btech",
            Location = "Kerala"
        };
    }

    [Fact]
    public async Task Register_ValidRequest_CreatesUserAndCandidate()
    {
        var (connection, db, service) =
            await CreateTestEnvironment();

        try
        {
            var result = await service.Register(
                Registration("test@example.com", TenantOne));

            Assert.NotNull(result.Response);
            Assert.Null(result.Error);
            Assert.False(result.Conflict);

            var user = await db.Users
                .Include(u => u.Candidate)
                .SingleAsync();

            Assert.Equal("test@example.com", user.Email);
            Assert.Equal(TenantOne, user.TenantId);

            Assert.NotEqual(ValidPassword, user.PasswordHash);

            Assert.True(
                BCrypt.Net.BCrypt.Verify(
                    ValidPassword, user.PasswordHash));

            Assert.Equal("Test Candidate", user.Candidate.Name);
            Assert.Equal(TenantOne, user.Candidate.TenantId);

            Assert.True(user.Candidate.Id > 0);
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task Register_WeakPassword_ReturnsError()
    {
        var (connection, db, service) =
            await CreateTestEnvironment();

        try
        {
            var request = Registration(
                "weak@example.com", TenantOne);

            request.Password = "weak";

            var result = await service.Register(request);

            Assert.Null(result.Response);
            Assert.NotNull(result.Error);
            Assert.False(result.Conflict);

            Assert.Equal(0, await db.Users.CountAsync());
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task Register_DuplicateEmailInSameTenant_ReturnsConflict()
    {
        var (connection, db, service) =
            await CreateTestEnvironment();

        try
        {
            await service.Register(
                Registration("same@example.com", TenantOne));

            var duplicate = await service.Register(
                Registration("same@example.com", TenantOne));

            Assert.Null(duplicate.Response);
            Assert.True(duplicate.Conflict);
            Assert.NotNull(duplicate.Error);

            Assert.Equal(1, await db.Users.CountAsync());
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task Register_SameEmailDifferentTenants_Succeeds()
    {
        var (connection, db, service) =
            await CreateTestEnvironment();

        try
        {
            var first = await service.Register(
                Registration("shared@example.com", TenantOne));

            var second = await service.Register(
                Registration("shared@example.com", TenantTwo));

            Assert.NotNull(first.Response);
            Assert.NotNull(second.Response);

            Assert.Equal(2, await db.Users.CountAsync());
            Assert.Equal(2, await db.Candidates.CountAsync());
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task Register_InvalidTenant_ReturnsError()
    {
        var (connection, db, service) =
            await CreateTestEnvironment();

        try
        {
            var result = await service.Register(
                Registration("invalid@example.com", Guid.NewGuid()));

            Assert.Null(result.Response);
            Assert.NotNull(result.Error);

            Assert.Equal(0, await db.Users.CountAsync());
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenAndUpdatesLastLogin()
    {
        var (connection, db, service) =
            await CreateTestEnvironment();

        try
        {
            await service.Register(
                Registration("login@example.com", TenantOne));

            var result = await service.Login(new LoginRequest
            {
                TenantId = TenantOne,
                Email = "login@example.com",
                Password = ValidPassword
            });

            Assert.NotNull(result.Response);
            Assert.Null(result.Error);

            var candidate = await db.Candidates.SingleAsync();

            Assert.NotNull(candidate.LastLoginAt);

            var token = new JwtSecurityTokenHandler()
                .ReadJwtToken(result.Response.Token);

            Assert.Equal(
                TenantOne.ToString(),
                token.Claims.First(c => c.Type == "tenantId").Value);

            Assert.Equal(
                candidate.Id.ToString(),
                token.Claims.First(
                    c => c.Type == ClaimTypes.NameIdentifier).Value);
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsError()
    {
        var (connection, db, service) =
            await CreateTestEnvironment();

        try
        {
            await service.Register(
                Registration("wrong@example.com", TenantOne));

            var result = await service.Login(new LoginRequest
            {
                TenantId = TenantOne,
                Email = "wrong@example.com",
                Password = "WrongPassword@123"
            });

            Assert.Null(result.Response);
            Assert.NotNull(result.Error);
        }
        finally
        {
            await db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
