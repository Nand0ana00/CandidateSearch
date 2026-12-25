namespace CandidateSearch.API.Models;

public class Candidate
{
    public long Id { get; set; }

    public Guid UserId { get; set; }

    public Guid TenantId { get; set; }

    public string? Name { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? Education { get; set; }

    public string? Location { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }

    public User User { get; set; } = null!;
}
