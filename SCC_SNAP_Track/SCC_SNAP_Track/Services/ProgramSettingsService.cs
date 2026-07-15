using Microsoft.EntityFrameworkCore;
using SCC_SNAP_Track.Data;
using SCC_SNAP_Track.Models;

namespace SCC_SNAP_Track.Services;

public class ProgramSettingsService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public ProgramSettingsService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<AcademicProgram>> GetAllProgramsAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Programs
            .Include(p => p.Department)
            .OrderBy(p => p.Code)
            .ToListAsync();
    }

    public async Task<List<Department>> GetAllDepartmentsAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Departments.OrderBy(d => d.Name).ToListAsync();
    }

    public async Task<Department?> GetDeanDepartmentAsync(string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var dean = await db.DeanProfiles
            .Include(d => d.Department)
            .FirstOrDefaultAsync(d => d.UserId == userId);
        return dean?.Department;
    }

    public async Task<bool> UpdateRequiredHoursAsync(string programId, int requiredHours)
    {
        if (requiredHours <= 0)
            return false;

        await using var db = await _dbFactory.CreateDbContextAsync();
        var program = await db.Programs.FindAsync(programId);
        if (program is null)
            return false;

        program.RequiredHours = requiredHours;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string? Error)> CreateProgramAsync(
        string code, string name, string departmentId, int requiredHours)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return (false, "Code at Name ay kailangan.");
        if (requiredHours <= 0)
            return (false, "Required hours ay dapat higit sa 0.");

        await using var db = await _dbFactory.CreateDbContextAsync();

        var id = code.Trim().ToUpperInvariant();

        var exists = await db.Programs.AnyAsync(p => p.Id == id);
        if (exists)
            return (false, $"May existing na Program na '{id}'. Gamitin na lang ang Edit.");

        var deptExists = await db.Departments.AnyAsync(d => d.Id == departmentId);
        if (!deptExists)
            return (false, "Invalid Department.");

        db.Programs.Add(new AcademicProgram
        {
            Id = id,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            DepartmentId = departmentId,
            RequiredHours = requiredHours
        });

        await db.SaveChangesAsync();
        return (true, null);
    }
}