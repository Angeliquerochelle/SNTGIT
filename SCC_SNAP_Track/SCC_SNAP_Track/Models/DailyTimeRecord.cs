using System.ComponentModel.DataAnnotations.Schema;

namespace SCC_SNAP_Track.Models;

public class DailyTimeRecord
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public StudentProfile? Student { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public double TotalHours { get; set; }
    public string Status { get; set; } = "Draft";

    public string? GeneratedByUserId { get; set; }
    [ForeignKey(nameof(GeneratedByUserId))]
    public ApplicationUser? GeneratedBy { get; set; }

    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = [];
}