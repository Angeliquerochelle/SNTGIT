using System.ComponentModel.DataAnnotations.Schema;

namespace SCC_SNAP_Track.Models;

public class Evaluation
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public StudentProfile? Student { get; set; }

    public string EvaluatedByUserId { get; set; } = string.Empty;
    [ForeignKey(nameof(EvaluatedByUserId))]
    public ApplicationUser? EvaluatedBy { get; set; }

    public DateTime EvaluationDate { get; set; }
    public string Comments { get; set; } = string.Empty;
    public int AttendanceRating { get; set; }
    public int PerformanceRating { get; set; }
    public int BehaviorRating { get; set; }
    public int SkillsRating { get; set; }
    public double OverallRating { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}