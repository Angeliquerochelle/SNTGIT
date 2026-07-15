using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SCC_SNAP_Track.Models;
using System.Reflection;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace SCC_SNAP_Track.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // ── User Profile Tables ───────────────────────────────────
    public DbSet<AdminProfile> AdminProfiles => Set<AdminProfile>();
    public DbSet<DeanProfile> DeanProfiles => Set<DeanProfile>();
    public DbSet<CoordinatorProfile> CoordinatorProfiles => Set<CoordinatorProfile>();
    public DbSet<SupervisorProfile> SupervisorProfiles => Set<SupervisorProfile>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();

    // ── Core Tables ───────────────────────────────────────────
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<DailyTimeRecord> DailyTimeRecords => Set<DailyTimeRecord>();
    public DbSet<Evaluation> Evaluations => Set<Evaluation>();
    public DbSet<ApprovalRequest> ApprovalRequests => Set<ApprovalRequest>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<OjtLocation> OjtLocations => Set<OjtLocation>();

    // ── Lookup Tables ───────────────────────────────────────────
    public DbSet<Gender> Genders => Set<Gender>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<AcademicProgram> Programs => Set<AcademicProgram>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Lookup tables use string Ids assigned by the seeder (not DB-generated)
        builder.Entity<Gender>().Property(g => g.Id).ValueGeneratedNever();
        builder.Entity<Department>().Property(d => d.Id).ValueGeneratedNever();
        builder.Entity<AcademicYear>().Property(a => a.Id).ValueGeneratedNever();
        builder.Entity<AcademicProgram>().Property(p => p.Id).ValueGeneratedNever();

        // FK relationships are optional (nullable) — existing rows without
        // a selected lookup value shouldn't break, and lookups are never
        // deleted just because a profile is deleted.
        builder.Entity<StudentProfile>()
            .HasOne(s => s.Program)
            .WithMany()
            .HasForeignKey(s => s.ProgramId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<StudentProfile>()
            .HasOne(s => s.Gender)
            .WithMany()
            .HasForeignKey(s => s.GenderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<StudentProfile>()
            .HasOne(s => s.AcademicYear)
            .WithMany()
            .HasForeignKey(s => s.AcademicYearId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<CoordinatorProfile>()
            .HasOne(c => c.Department)
            .WithMany()
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<CoordinatorProfile>()
            .HasOne(c => c.Gender)
            .WithMany()
            .HasForeignKey(c => c.GenderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<DeanProfile>()
            .HasOne(d => d.Department)
            .WithMany()
            .HasForeignKey(d => d.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<DeanProfile>()
            .HasOne(d => d.Gender)
            .WithMany()
            .HasForeignKey(d => d.GenderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<AdminProfile>()
            .HasOne(a => a.Gender)
            .WithMany()
            .HasForeignKey(a => a.GenderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<SupervisorProfile>()
            .HasOne(s => s.Gender)
            .WithMany()
            .HasForeignKey(s => s.GenderId)
            .OnDelete(DeleteBehavior.SetNull);

        // ── Company → SubmittedBy (Restrict, audit trail — don't delete
        // the company approval history just because a user is removed) ──
        builder.Entity<Company>()
            .HasOne(c => c.SubmittedBy)
            .WithMany()
            .HasForeignKey(c => c.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── DailyTimeRecord relationships ───────────────────────
        // A DTR groups many AttendanceRecords for one student over a period.
        // SetNull on delete: deleting a DTR un-links its attendance rows
        // instead of deleting the underlying time-in/out data.
        builder.Entity<AttendanceRecord>()
            .HasOne(a => a.DailyTimeRecord)
            .WithMany(d => d.AttendanceRecords)
            .HasForeignKey(a => a.DailyTimeRecordId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<DailyTimeRecord>()
            .HasOne(d => d.Student)
            .WithMany()
            .HasForeignKey(d => d.StudentProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        // GeneratedByUserId / ApprovedByUserId are loose string FKs into
        // AspNetUsers — same pattern as Report.GeneratedByUserId. Restrict
        // prevents deleting a user from cascading into DTR history.
        builder.Entity<DailyTimeRecord>()
            .HasOne(d => d.GeneratedBy)
            .WithMany()
            .HasForeignKey(d => d.GeneratedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── AcademicProgram → Department ────────────────────────
        builder.Entity<AcademicProgram>()
            .HasOne(p => p.Department)
            .WithMany()
            .HasForeignKey(p => p.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        // ── StudentProfile → OjtLocation (optional, per-site override) ──
        builder.Entity<StudentProfile>()
            .HasOne(s => s.OjtLocation)
            .WithMany(l => l.Students)
            .HasForeignKey(s => s.OjtLocationId)
            .OnDelete(DeleteBehavior.SetNull);

        // ── ApprovalRequest relationships ───────────────────────
        // Restrict on all three: prevents SQL Server "multiple cascade
        // paths" error (Student → AttendanceRecord → ApprovalRequest AND
        // Student → ApprovalRequest directly would otherwise conflict).
        // Approval history should never auto-delete anyway — it's an audit trail.
        builder.Entity<ApprovalRequest>()
            .HasOne(a => a.Student)
            .WithMany()
            .HasForeignKey(a => a.StudentProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApprovalRequest>()
            .HasOne(a => a.AttendanceRecord)
            .WithMany()
            .HasForeignKey(a => a.AttendanceRecordId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApprovalRequest>()
            .HasOne(a => a.DailyTimeRecord)
            .WithMany()
            .HasForeignKey(a => a.DailyTimeRecordId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApprovalRequest>()
            .HasOne(a => a.Company)
            .WithMany()
            .HasForeignKey(a => a.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Report → Student (Restrict, same reasoning — reports are history) ──
        builder.Entity<Report>()
            .HasOne(r => r.GeneratedBy)
            .WithMany()
            .HasForeignKey(r => r.GeneratedByUserId)
            .OnDelete(DeleteBehavior.Restrict);


        // ── Evaluation → Student (Restrict) ─────────────────────
        builder.Entity<Evaluation>()
             .HasOne(e => e.EvaluatedBy)
             .WithMany()
             .HasForeignKey(e => e.EvaluatedByUserId)
             .OnDelete(DeleteBehavior.Restrict);
    }
}