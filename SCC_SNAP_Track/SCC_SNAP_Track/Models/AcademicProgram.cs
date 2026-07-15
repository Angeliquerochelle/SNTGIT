using System.ComponentModel.DataAnnotations.Schema;
namespace SCC_SNAP_Track.Models;

[Table("Programs")]
public class AcademicProgram
{
    public string Id { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public int? RequiredHours { get; set; }
}