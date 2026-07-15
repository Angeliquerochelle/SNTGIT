namespace SCC_SNAP_Track.Models;

public class StudentProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleInitial { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactNo { get; set; } = string.Empty;
    public string? ProgramId { get; set; }
    public AcademicProgram? Program { get; set; }
    public string? GenderId { get; set; }
    public Gender? Gender { get; set; }
    public string? AcademicYearId { get; set; }
    public AcademicYear? AcademicYear { get; set; }
    public string Section { get; set; } = string.Empty;
    public int HoursRequired { get; set; }
    public int HoursCompleted { get; set; } = 0;
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }
    public int? OjtLocationId { get; set; }
    public OjtLocation? OjtLocation { get; set; }
    public DateTime? OjtStartDate { get; set; }
    public DateTime? OjtEndDate { get; set; }
    public string OjtStatus { get; set; } = "Pending";
    public string? ProfileImageBase64 { get; set; }
    public string? ProfileImageType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = [];
    public ICollection<Evaluation> Evaluations { get; set; } = [];
    public string FullName => string.IsNullOrWhiteSpace(MiddleInitial)
        ? $"{FirstName} {LastName}"
        : $"{FirstName} {MiddleInitial.TrimEnd('.')}. {LastName}";
}