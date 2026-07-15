namespace SCC_SNAP_Track.Models;

// Redesigned for a 4-punch DTR (AM Time In/Out, PM Time In/Out), matching
// the school's paper Daily Time Record form.
//
// There is intentionally no Status / RejectionReason / ApprovedByUserId here
// anymore. A punch is validated against the geofence the moment it's
// captured (see GeofenceHelper) — if the student is outside the allowed
// radius, the punch is rejected on the spot and never written to the
// database at all. That means every AttendanceRecord that DOES exist was
// already confirmed to be within the OJT location, so there is nothing left
// for a supervisor to approve at the punch level. Supervisors now only do
// final approval at the DailyTimeRecord (DTR period) level.
public class AttendanceRecord
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public StudentProfile? Student { get; set; }
    public DateTime Date { get; set; }

    // ── Morning session ──────────────────────────────────────────────
    public DateTime? AmTimeIn { get; set; }
    public string? AmTimeInImageBase64 { get; set; }
    public string? AmTimeInImageType { get; set; }
    public double? AmTimeInLatitude { get; set; }
    public double? AmTimeInLongitude { get; set; }

    public DateTime? AmTimeOut { get; set; }
    public string? AmTimeOutImageBase64 { get; set; }
    public string? AmTimeOutImageType { get; set; }
    public double? AmTimeOutLatitude { get; set; }
    public double? AmTimeOutLongitude { get; set; }

    // ── Afternoon session ────────────────────────────────────────────
    public DateTime? PmTimeIn { get; set; }
    public string? PmTimeInImageBase64 { get; set; }
    public string? PmTimeInImageType { get; set; }
    public double? PmTimeInLatitude { get; set; }
    public double? PmTimeInLongitude { get; set; }

    public DateTime? PmTimeOut { get; set; }
    public string? PmTimeOutImageBase64 { get; set; }
    public string? PmTimeOutImageType { get; set; }
    public double? PmTimeOutLatitude { get; set; }
    public double? PmTimeOutLongitude { get; set; }

    // Sum of (AmTimeOut - AmTimeIn) + (PmTimeOut - PmTimeIn), recalculated
    // every time a punch for this day is saved.
    public double TotalHours { get; set; }

    public int? DailyTimeRecordId { get; set; }
    public DailyTimeRecord? DailyTimeRecord { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Convenience flags for UI (not stored — computed).
    public bool IsAmComplete => AmTimeIn.HasValue && AmTimeOut.HasValue;
    public bool IsPmComplete => PmTimeIn.HasValue && PmTimeOut.HasValue;
    public bool IsFullDayComplete => IsAmComplete && IsPmComplete;
}