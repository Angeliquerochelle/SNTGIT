namespace SCC_SNAP_Track.Models;

public class SupervisorProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleInitial { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactNo { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? GenderId { get; set; }
    public Gender? Gender { get; set; }
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }
    public string? ProfileImageBase64 { get; set; }
    public string? ProfileImageType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string FullName => string.IsNullOrWhiteSpace(MiddleInitial)
        ? $"{FirstName} {LastName}"
        : $"{FirstName} {MiddleInitial.TrimEnd('.')}. {LastName}";
}