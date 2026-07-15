using System.ComponentModel.DataAnnotations.Schema;

namespace SCC_SNAP_Track.Models;

public class Report
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public StudentProfile? Student { get; set; }

    public string GeneratedByUserId { get; set; } = string.Empty;
    [ForeignKey(nameof(GeneratedByUserId))]
    public ApplicationUser? GeneratedBy { get; set; }

    public double TotalHoursRendered { get; set; }
    public int TotalPresentDays { get; set; }
    public int TotalAbsentDays { get; set; }
    public string ReportType { get; set; } = "Monthly"; // Daily, Weekly, Monthly, Final
    public string Period { get; set; } = string.Empty; // e.g. "June 2026"
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}