using System.ComponentModel.DataAnnotations;

namespace CandidateSearch.API.DTOs;

public class RegisterRequest
{
    [Required]
    public Guid TenantId { get; set; }

    [Required, EmailAddress, MaxLength(320)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8), MaxLength(72)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Education { get; set; }
    public string? Location { get; set; }
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    public Guid TenantId { get; set; }
}
