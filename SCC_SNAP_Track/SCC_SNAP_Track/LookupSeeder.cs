using Microsoft.EntityFrameworkCore;
using SCC_SNAP_Track.Data;
using SCC_SNAP_Track.Models;
namespace SCC_SNAP_Track;

// Seeds the lookup tables (Genders, Departments, Programs, AcademicYears)
// used by dropdowns across the Student / Coordinator / Dean profile forms.
//
// "Seed once" behavior: each table is only seeded if it's completely EMPTY.
// Once at least one row exists (whether from this seeder or added manually
// via the UI), the table is left alone forever — even if new default rows
// are added to this file later, and even if the admin deletes rows via the
// UI afterward. This keeps deletes permanent.
public static class LookupSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await SeedGendersAsync(db);
        await SeedDepartmentsAsync(db);
        await SeedProgramsAsync(db);
        await SeedAcademicYearsAsync(db);
        await db.SaveChangesAsync();
    }

    private static async Task SeedGendersAsync(AppDbContext db)
    {
        if (await db.Genders.AnyAsync()) return; // already has data — never touch again

        var rows = new[]
        {
            new Gender { Id = "male",   Code = "M", Name = "Male" },
            new Gender { Id = "female", Code = "F", Name = "Female" },
        };
        db.Genders.AddRange(rows);
    }

    private static async Task SeedDepartmentsAsync(AppDbContext db)
    {
        if (await db.Departments.AnyAsync()) return; // already has data — never touch again

        var rows = new[]
        {
            // NOTE: "ccis" ginamit dito base sa title page ng thesis mo
            // ("College of Computing In Information Sciences"). Kung mali
            // ito, palitan mo lang ang Id/Code/Name dito — hindi apektado
            // ang ibang lookup tables.
            new Department { Id = "ccis", Code = "CCIS", Name = "College of Computing In Information Sciences", DefaultRequiredHours = 480 },
            new Department { Id = "cbe",  Code = "CBE",  Name = "College of Business Education" },
            new Department { Id = "coe",  Code = "COE",  Name = "College of Education" },
            new Department { Id = "cas",  Code = "CAS",  Name = "College of Arts and Sciences" },
            new Department { Id = "coe-eng", Code = "COE-ENG", Name = "College of Engineering" },
        };
        db.Departments.AddRange(rows);
    }

    private static async Task SeedProgramsAsync(AppDbContext db)
    {
        if (await db.Programs.AnyAsync()) return; // already has data — never touch again

        var rows = new[]
        {
            // Lahat ng CCIS programs — 480 required hours base sa sinabi mong
            // CHED requirement para sa IT. Palitan mo na lang ang numero kung
            // may ibang exact number ang BSCS/BSIS/BLIS.
            new AcademicProgram { Id = "bsit", Code = "BSIT", Name = "BS Information Technology", DepartmentId = "ccis", RequiredHours = 480 },
            new AcademicProgram { Id = "bscs", Code = "BSCS", Name = "BS Computer Science",        DepartmentId = "ccis", RequiredHours = 480 },
            new AcademicProgram { Id = "bsis", Code = "BSIS", Name = "BS Information Systems",     DepartmentId = "ccis", RequiredHours = 480 },
            new AcademicProgram { Id = "blis", Code = "BLIS", Name = "Bachelor of Library and Information Science", DepartmentId = "ccis", RequiredHours = 480 },

            // Ibang department, walang RequiredHours default muna — puwedeng
            // i-set ng kanya-kanyang Dean sa Manage Programs page.
            new AcademicProgram { Id = "bsba", Code = "BSBA", Name = "BS Business Administration", DepartmentId = "cbe" },
            new AcademicProgram { Id = "bsed", Code = "BSEd", Name = "BS Education",               DepartmentId = "coe" },
            new AcademicProgram { Id = "bsa",  Code = "BSA",  Name = "BS Accountancy",              DepartmentId = "cbe" },
        };
        db.Programs.AddRange(rows);
    }

    private static async Task SeedAcademicYearsAsync(AppDbContext db)
    {
        if (await db.AcademicYears.AnyAsync()) return; // already has data — never touch again

        var currentYear = DateTime.UtcNow.Year;
        var rows = new List<AcademicYear>();
        for (var start = currentYear - 2; start <= currentYear + 1; start++)
        {
            var id = $"{start}-{start + 1}";
            rows.Add(new AcademicYear
            {
                Id = id,
                StartYear = (short)start,
                EndYear = (short)(start + 1)
            });
        }
        db.AcademicYears.AddRange(rows);
    }
}