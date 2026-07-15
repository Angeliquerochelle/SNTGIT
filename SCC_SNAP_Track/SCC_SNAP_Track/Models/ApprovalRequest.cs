namespace SCC_SNAP_Track.Models;

public class ApprovalRequest
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public StudentProfile? Student { get; set; }
    public string Type { get; set; } = string.Empty; // "Attendance" | "DTR" | "Deployment"
    public string Status { get; set; } = "Pending";
    public string RequestedByUserId { get; set; } = string.Empty;
    public string? ReviewedByUserId { get; set; }
    public string? Notes { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public int? AttendanceRecordId { get; set; }
    public AttendanceRecord? AttendanceRecord { get; set; }
    public int? DailyTimeRecordId { get; set; }
    public DailyTimeRecord? DailyTimeRecord { get; set; }

    // 🆕 The company the student is applying to work at (Deployment type only)
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }
}