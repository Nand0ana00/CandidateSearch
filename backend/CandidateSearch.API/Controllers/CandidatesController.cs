using System.Security.Claims;
using CandidateSearch.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CandidateSearch.API.Controllers;

[ApiController]
[Route("api/candidates")]
[Authorize]
public class CandidatesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CandidatesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? name = null,
        [FromQuery] string? gender = null,
        [FromQuery] string? education = null,
        [FromQuery] int? minAge = null,
        [FromQuery] int? maxAge = null,
        [FromQuery] string? location = null,
        [FromQuery] DateTimeOffset? createdFrom = null,
        [FromQuery] DateTimeOffset? createdTo = null,
        [FromQuery] DateTimeOffset? lastLoginFrom = null,
        [FromQuery] DateTimeOffset? lastLoginTo = null,
        [FromQuery] string sortBy = "createdAt",
        [FromQuery] string sortOrder = "desc")
    {
        // Get logged-in candidate ID and tenant ID from JWT
        var candidateId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        var tenantId = User.FindFirstValue("tenantId");

        if (!long.TryParse(candidateId, out var currentCandidateId) ||
            !Guid.TryParse(tenantId, out var currentTenantId))
        {
            return Unauthorized();
        }

        // Validate pagination
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                message = "Invalid pagination parameters."
            });
        }

        if (name?.Length > 150 ||
            gender?.Length > 30 ||
            education?.Length > 100 ||
            location?.Length > 150)
        {
            return BadRequest(new
            {
                message = "One or more search parameters exceed the allowed length."
            });
        }

        // Normalize date filters to UTC
        if (createdFrom.HasValue)
            createdFrom = createdFrom.Value.ToUniversalTime();

        if (createdTo.HasValue)
            createdTo = createdTo.Value.ToUniversalTime();

        if (lastLoginFrom.HasValue)
            lastLoginFrom = lastLoginFrom.Value.ToUniversalTime();

        if (lastLoginTo.HasValue)
            lastLoginTo = lastLoginTo.Value.ToUniversalTime();

        // Validate age range
        if ((minAge.HasValue && (minAge < 0 || minAge > 120)) ||
            (maxAge.HasValue && (maxAge < 0 || maxAge > 120)) ||
            (minAge.HasValue && maxAge.HasValue && minAge > maxAge))
        {
            return BadRequest(new
            {
                message = "Invalid age range."
            });
        }

        // Validate date ranges
        if ((createdFrom.HasValue && createdTo.HasValue &&
             createdFrom > createdTo) ||
            (lastLoginFrom.HasValue && lastLoginTo.HasValue &&
             lastLoginFrom > lastLoginTo))
        {
            return BadRequest(new
            {
                message = "Invalid date range."
            });
        }

        // Validate sorting
        sortBy = sortBy.Trim().ToLowerInvariant();
        sortOrder = sortOrder.Trim().ToLowerInvariant();

        var allowedSortFields = new[]
        {
            "name",
            "age",
            "dateofbirth",
            "createdat",
            "lastloginat"
        };

        if (!allowedSortFields.Contains(sortBy))
        {
            return BadRequest(new
            {
                message = "Invalid sort field."
            });
        }

        if (sortOrder != "asc" && sortOrder != "desc")
        {
            return BadRequest(new
            {
                message = "Invalid sort order."
            });
        }

        // Calculate pagination safely
        var skip = (long)(page - 1) * pageSize;

        // Base query: enforce tenant isolation
        // and exclude the currently logged-in candidate
        var query = _db.Candidates
            .AsNoTracking()
            .Where(c =>
                c.TenantId == currentTenantId &&
                c.Id != currentCandidateId);

        // Name filter
        if (!string.IsNullOrWhiteSpace(name))
        {
            var searchName = name.Trim();

            query = query.Where(c =>
                EF.Functions.ILike(
                    c.Name!,
                    $"%{searchName}%"));
        }

        // Gender filter
        if (!string.IsNullOrWhiteSpace(gender))
        {
            var searchGender = gender.Trim();

            query = query.Where(c =>
                EF.Functions.ILike(
                    c.Gender!,
                    searchGender));
        }

        // Education multi-select filter
        if (!string.IsNullOrWhiteSpace(education))
        {
            var educationList = education
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim())
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (educationList.Count > 0)
            {
                query = query.Where(c =>
                    c.Education != null &&
                    educationList.Contains(c.Education));
            }
        }

        // Location filter
        if (!string.IsNullOrWhiteSpace(location))
        {
            var searchLocation = location.Trim();

            query = query.Where(c =>
                EF.Functions.ILike(
                    c.Location!,
                    $"%{searchLocation}%"));
        }

        // Age filters
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (minAge.HasValue)
        {
            var latestDob = today.AddYears(-minAge.Value);

            query = query.Where(c =>
                c.DateOfBirth.HasValue &&
                c.DateOfBirth.Value <= latestDob);
        }

        if (maxAge.HasValue)
        {
            var earliestDob = today
                .AddYears(-(maxAge.Value + 1))
                .AddDays(1);

            query = query.Where(c =>
                c.DateOfBirth.HasValue &&
                c.DateOfBirth.Value >= earliestDob);
        }

        // Created date filters
        if (createdFrom.HasValue)
        {
            query = query.Where(c =>
                c.CreatedAt >= createdFrom.Value);
        }

        if (createdTo.HasValue)
        {
            query = query.Where(c =>
                c.CreatedAt <= createdTo.Value);
        }

        // Last login date filters
        if (lastLoginFrom.HasValue)
        {
            query = query.Where(c =>
                c.LastLoginAt.HasValue &&
                c.LastLoginAt.Value >= lastLoginFrom.Value);
        }

        if (lastLoginTo.HasValue)
        {
            query = query.Where(c =>
                c.LastLoginAt.HasValue &&
                c.LastLoginAt.Value <= lastLoginTo.Value);
        }

        // Sorting with stable secondary ordering
        query = (sortBy, sortOrder) switch
        {
            ("name", "asc") =>
                query.OrderBy(c => c.Name)
                     .ThenBy(c => c.Id),

            ("name", "desc") =>
                query.OrderByDescending(c => c.Name)
                     .ThenBy(c => c.Id),

            // Younger candidates first
            ("age", "asc") =>
                query.OrderBy(c => c.DateOfBirth == null)
                     .ThenByDescending(c => c.DateOfBirth)
                     .ThenBy(c => c.Id),

            // Older candidates first
            ("age", "desc") =>
                query.OrderBy(c => c.DateOfBirth == null)
                     .ThenBy(c => c.DateOfBirth)
                     .ThenBy(c => c.Id),

            ("dateofbirth", "asc") =>
                query.OrderBy(c => c.DateOfBirth)
                     .ThenBy(c => c.Id),

            ("dateofbirth", "desc") =>
                query.OrderByDescending(c => c.DateOfBirth)
                     .ThenBy(c => c.Id),

            ("createdat", "asc") =>
                query.OrderBy(c => c.CreatedAt)
                     .ThenBy(c => c.Id),

            ("createdat", "desc") =>
                query.OrderByDescending(c => c.CreatedAt)
                     .ThenBy(c => c.Id),

            ("lastloginat", "asc") =>
                query.OrderBy(c => c.LastLoginAt)
                     .ThenBy(c => c.Id),

            ("lastloginat", "desc") =>
                query.OrderByDescending(c => c.LastLoginAt)
                     .ThenBy(c => c.Id),

            _ => query
        };

        // Get total count after applying filters
        var totalCount = await query.CountAsync();

        // Retrieve paginated candidates
        var candidates = await query
            .Skip((int)Math.Min(skip, int.MaxValue))
            .Take(pageSize)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.DateOfBirth,
                c.Gender,
                c.Education,
                c.Location,
                c.CreatedAt,
                c.LastLoginAt
            })
            .ToListAsync();

        // Return paginated response
        return Ok(new
        {
            page,
            pageSize,
            totalCount,
            items = candidates
        });
    }
}
