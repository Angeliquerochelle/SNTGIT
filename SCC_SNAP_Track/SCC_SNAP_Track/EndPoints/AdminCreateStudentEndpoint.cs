using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCC_SNAP_Track.Data;
using SCC_SNAP_Track.Models;

namespace SCC_SNAP_Track;

public static class AdminCreateStudentEndpoint
{
    private const string StudentEmailDomain = "@southernchristiancollege.edu.ph";

    public static void MapAdminCreateStudentEndpoint(this WebApplication app)
    {
        app.MapPost("/admin/students/create", async (
            [FromForm] string firstName,
            [FromForm] string lastName,
            [FromForm] string email,
            [FromForm] string studentNo,
            [FromForm] string? contactNo,
            [FromForm] string? programId,
            [FromForm] string? genderId,
            [FromForm] string? academicYearId,
            [FromForm] string? section,
            [FromForm] string? companyIdRaw,
            HttpContext httpContext,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext dbContext) =>
        {
            // ── Admin-only guard ──────────────────────────────────────
            // This endpoint is reachable only from the authenticated admin
            // area, but minimal API endpoints don't inherit page-level
            // [Authorize] attributes automatically, so the check is
            // enforced explicitly here too.
            if (!httpContext.User.IsInRole("Admin"))
            {
                return Results.Forbid();
            }

            // ── Validation ────────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(studentNo))
            {
                return Results.BadRequest(new { error = "missing", message = "First name, last name, email, and student number are required." });
            }

            if (!email.Trim().EndsWith(StudentEmailDomain, StringComparison.OrdinalIgnoreCase))
            {
                return Results.BadRequest(new { error = "schoolemail", message = $"Email must be a {StudentEmailDomain} address." });
            }

            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                return Results.BadRequest(new { error = "exists", message = "An account with that email already exists." });
            }

            // ── Generate password and create the auth account ────────
            var generatedPassword = PasswordGenerator.Generate();

            var newUser = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = $"{firstName} {lastName}",
                Role = "Student",
                EmailConfirmed = true,
                IsActive = true
            };

            var createResult = await userManager.CreateAsync(newUser, generatedPassword);
            if (!createResult.Succeeded)
            {
                var firstError = createResult.Errors.FirstOrDefault()?.Description ?? "Unknown error creating account.";
                return Results.BadRequest(new { error = "identity", message = firstError });
            }

            if (!await roleManager.RoleExistsAsync("Student"))
            {
                await roleManager.CreateAsync(new IdentityRole("Student"));
            }

            await userManager.AddToRoleAsync(newUser, "Student");

            // ── Optional CompanyId ─────────────────────────────────────
            int? companyId = null;
            if (!string.IsNullOrWhiteSpace(companyIdRaw) && int.TryParse(companyIdRaw, out var parsedCompanyId))
            {
                var companyExists = await dbContext.Companies.AnyAsync(c => c.Id == parsedCompanyId);
                if (companyExists)
                {
                    companyId = parsedCompanyId;
                }
            }

            // ── Validate optional lookup FKs — silently drop if the
            // submitted Id doesn't exist rather than failing the request ─
            string? validProgramId = null;
            if (!string.IsNullOrWhiteSpace(programId) &&
                await dbContext.Programs.AnyAsync(p => p.Id == programId))
            {
                validProgramId = programId;
            }

            string? validGenderId = null;
            if (!string.IsNullOrWhiteSpace(genderId) &&
                await dbContext.Genders.AnyAsync(g => g.Id == genderId))
            {
                validGenderId = genderId;
            }

            string? validAcademicYearId = null;
            if (!string.IsNullOrWhiteSpace(academicYearId) &&
                await dbContext.AcademicYears.AnyAsync(a => a.Id == academicYearId))
            {
                validAcademicYearId = academicYearId;
            }

            // ── Create the StudentProfile row ──────────────────────────
            var studentProfile = new StudentProfile
            {
                UserId = newUser.Id,
                StudentNo = studentNo.Trim(),
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                Email = email.Trim(),
                ContactNo = contactNo?.Trim() ?? string.Empty,
                ProgramId = validProgramId,
                GenderId = validGenderId,
                AcademicYearId = validAcademicYearId,
                Section = section?.Trim() ?? string.Empty,
                CompanyId = companyId,
                OjtStatus = "Pending"
            };

            dbContext.StudentProfiles.Add(studentProfile);

            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                // Roll back the auth account if the profile insert fails,
                // so we never leave an orphaned login with no profile.
                await userManager.DeleteAsync(newUser);
                return Results.BadRequest(new { error = "profile", message = "Could not save student profile. Please try again." });
            }

            // Password is returned exactly once here so the admin can copy
            // and share it. It is never stored anywhere in plain text —
            // userManager.CreateAsync already hashed it before this point.
            return Results.Ok(new
            {
                success = true,
                studentId = studentProfile.Id,
                email = newUser.Email,
                password = generatedPassword
            });
        })
        .RequireAuthorization()
        .DisableAntiforgery();
    }
}