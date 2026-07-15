namespace SCC_SNAP_Track.Models;

public class AcademicYear
{
    public string Id { get; set; } = string.Empty;
    public short? StartYear { get; set; }
    public short? EndYear { get; set; }
    public string Label => StartYear.HasValue && EndYear.HasValue
        ? $"{StartYear}-{EndYear}"
        : Id;
}