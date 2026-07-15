using System.ComponentModel.DataAnnotations.Schema;

namespace SCC_SNAP_Track.Models;

public class Company
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string ContactNo { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double AllowedRadiusMeters { get; set; } = 50;
    public bool IsActive { get; set; } = true;

    // ── Approval workflow ────────────────────────────────────
    // Pending: newly submitted by a supervisor, awaiting Admin review.
    // Approved: Admin confirmed, company/students may proceed normally.
    // Rejected: Admin declined; RejectionReason explains why.
    // Blocked: Admin disabled an already-approved company.
    public string Status { get; set; } = "Pending";

    public string? SubmittedByUserId { get; set; }
    [ForeignKey(nameof(SubmittedByUserId))]
    public ApplicationUser? SubmittedBy { get; set; }

    public string? RejectionReason { get; set; }
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StudentProfile> Students { get; set; } = [];
    public ICollection<SupervisorProfile> Supervisors { get; set; } = [];
}