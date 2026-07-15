namespace SCC_SNAP_Track.Models;

public class Department
{
    public string Id { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Name { get; set; }
    public int? DefaultRequiredHours { get; set; }
}