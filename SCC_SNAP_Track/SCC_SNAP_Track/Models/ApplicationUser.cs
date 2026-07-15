using Microsoft.AspNetCore.Identity;

namespace SCC_SNAP_Track.Models;

public class ApplicationUser : IdentityUser
{
    public string Role { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}