using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCC_SNAP_Track.Data;
using SCC_SNAP_Track.Models;
using SCC_SNAP_Track.Services;
using System.Text.Json;

namespace SCC_SNAP_Track.EndPoints;

public static class RegisterEndpoint
{
    private static readonly HashSet<string> AllowedRoles =
        new(StringComparer.OrdinalIgnoreCase) { "Student", "Dean", "Coordinator", "Supervisor" };

    private const string StudentEmailDomain = "@southernchristiancollege.edu.ph";

    public static void MapRegisterEndpoint(this WebApplication app)
    {
        // ── Main registration ────────────────────────────────────────
        app.MapPost("/account/register", async (
            [FromForm] string role,
            [FromForm] string firstName,
            [FromForm] string? middleInitial,
            [FromForm] string lastName,
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] string? contactNo,
            [FromForm] string? studentNo,
            [FromForm] string? programId,
            [FromForm] string? genderId,
            [FromForm] string? academicYearId,
            [FromForm] string? section,
            [FromForm] string? departmentId,
            [FromForm] string? position,
            [FromForm] string? companyIdRaw,
            [FromForm(Name = "g-recaptcha-response")] string? captchaToken,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext dbContext,
            OtpService otpService,
            EmailSender emailSender,
            IConfiguration config) =>
        {
            // ── 1. Verify CAPTCHA ────────────────────────────────────────
            var secretKey = config["Recaptcha:SecretKey"];
            var isDev = string.IsNullOrWhiteSpace(secretKey) || secretKey == "6LeIxAcTAAAAAGG-vFI1TnRWxMZNFuojJ4WifJWe";
            if (!isDev && !await VerifyCaptchaAsync(captchaToken, secretKey))
                return Results.Redirect("/register?error=captcha");

            // ── 2. Basic required-field check ────────────────────────
            if (string.IsNullOrWhiteSpace(role) ||
                string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return Results.Redirect("/register?error=missing");
            }

            // ── 3. Role allow-list ───────────────────────────────────
            if (!AllowedRoles.Contains(role))
                return Results.Redirect("/register?error=role");

            var normalizedRole = AllowedRoles.First(r =>
                string.Equals(r, role, StringComparison.OrdinalIgnoreCase));

            // ── 4. Student-only validations ──────────────────────────
            if (normalizedRole == "Student" &&
                !email.Trim().EndsWith(StudentEmailDomain, StringComparison.OrdinalIgnoreCase))
                return Results.Redirect("/register?error=schoolemail");

            if (normalizedRole == "Student" && string.IsNullOrWhiteSpace(studentNo))
                return Results.Redirect("/register?error=studentno");

            // ── 5. Duplicate email check ─────────────────────────────
            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null)
                return Results.Redirect("/register?error=exists");

            // ── 6. Normalize middle initial ──────────────────────────
            var normalizedMI = string.IsNullOrWhiteSpace(middleInitial)
                ? null
                : middleInitial.Trim().TrimEnd('.').ToUpper();

            // ── 7. Create auth account (not yet confirmed) ───────────
            var newUser = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = normalizedMI is null
                    ? $"{firstName} {lastName}"
                    : $"{firstName} {normalizedMI}. {lastName}",
                Role = normalizedRole,
                EmailConfirmed = false,
                IsActive = true
            };

            var createResult = await userManager.CreateAsync(newUser, password);
            if (!createResult.Succeeded)
            {
                var firstError = createResult.Errors.FirstOrDefault()?.Description ?? "unknown";
                return Results.Redirect($"/register?error=identity&detail={Uri.EscapeDataString(firstError)}");
            }

            if (!await roleManager.RoleExistsAsync(normalizedRole))
                await roleManager.CreateAsync(new IdentityRole(normalizedRole));

            await userManager.AddToRoleAsync(newUser, normalizedRole);

            // ── 8. Parse optional CompanyId ──────────────────────────
            int? companyId = null;
            if (!string.IsNullOrWhiteSpace(companyIdRaw) &&
                int.TryParse(companyIdRaw, out var parsedCompanyId) &&
                await dbContext.Companies.AnyAsync(c => c.Id == parsedCompanyId))
            {
                companyId = parsedCompanyId;
            }

            // ── 9. Validate optional lookup FKs ─────────────────────
            // 🆕 Fetch the actual Program entity (not just validate the id) so we
            // can pull its RequiredHours — this is what was missing before, which
            // is why students who registered via /register always ended up with
            // HoursRequired = 0 instead of the program's default (e.g. 480 for BSIT).
            AcademicProgram? selectedProgram = null;
            if (!string.IsNullOrWhiteSpace(programId))
                selectedProgram = await dbContext.Programs.FirstOrDefaultAsync(p => p.Id == programId);
            string? validProgramId = selectedProgram?.Id;

            string? validGenderId = null;
            if (!string.IsNullOrWhiteSpace(genderId) &&
                await dbContext.Genders.AnyAsync(g => g.Id == genderId))
                validGenderId = genderId;

            string? validAcademicYearId = null;
            if (!string.IsNullOrWhiteSpace(academicYearId) &&
                await dbContext.AcademicYears.AnyAsync(a => a.Id == academicYearId))
                validAcademicYearId = academicYearId;

            string? validDepartmentId = null;
            if (!string.IsNullOrWhiteSpace(departmentId) &&
                await dbContext.Departments.AnyAsync(d => d.Id == departmentId))
                validDepartmentId = departmentId;

            // ── 10. Create role-specific profile row ─────────────────
            switch (normalizedRole)
            {
                case "Student":
                    dbContext.StudentProfiles.Add(new StudentProfile
                    {
                        UserId = newUser.Id,
                        StudentNo = studentNo!.Trim(),
                        FirstName = firstName.Trim(),
                        MiddleInitial = normalizedMI,
                        LastName = lastName.Trim(),
                        Email = email.Trim(),
                        ContactNo = contactNo?.Trim() ?? string.Empty,
                        ProgramId = validProgramId,
                        GenderId = validGenderId,
                        AcademicYearId = validAcademicYearId,
                        Section = section?.Trim() ?? string.Empty,
                        CompanyId = companyId,
                        // 🆕 Auto-fill from the selected program's required hours,
                        // same rule the Admin "Add Student" modal already follows.
                        HoursRequired = selectedProgram?.RequiredHours ?? 0,
                        OjtStatus = "Pending"
                    });
                    break;

                case "Dean":
                    dbContext.DeanProfiles.Add(new DeanProfile
                    {
                        UserId = newUser.Id,
                        FirstName = firstName.Trim(),
                        MiddleInitial = normalizedMI,
                        LastName = lastName.Trim(),
                        Email = email.Trim(),
                        ContactNo = contactNo?.Trim() ?? string.Empty,
                        DepartmentId = validDepartmentId,
                        GenderId = validGenderId
                    });
                    break;

                case "Coordinator":
                    dbContext.CoordinatorProfiles.Add(new CoordinatorProfile
                    {
                        UserId = newUser.Id,
                        FirstName = firstName.Trim(),
                        MiddleInitial = normalizedMI,
                        LastName = lastName.Trim(),
                        Email = email.Trim(),
                        ContactNo = contactNo?.Trim() ?? string.Empty,
                        DepartmentId = validDepartmentId,
                        GenderId = validGenderId
                    });
                    break;

                case "Supervisor":
                    dbContext.SupervisorProfiles.Add(new SupervisorProfile
                    {
                        UserId = newUser.Id,
                        FirstName = firstName.Trim(),
                        MiddleInitial = normalizedMI,
                        LastName = lastName.Trim(),
                        Email = email.Trim(),
                        ContactNo = contactNo?.Trim() ?? string.Empty,
                        Position = position?.Trim() ?? string.Empty,
                        CompanyId = companyId,
                        GenderId = validGenderId
                    });
                    break;
            }

            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch
            {
                await userManager.DeleteAsync(newUser);
                return Results.Redirect("/register?error=profile");
            }

            // ── 11. Send OTP automatically ───────────────────────────
            try
            {
                var otp = otpService.Generate(email);
                await emailSender.SendOtpAsync(email, otp);
            }
            catch
            {
                // OTP send failed — user can resend on verify page
            }

            return Results.Redirect($"/verify-email?email={Uri.EscapeDataString(email)}");
        }).DisableAntiforgery();


        // ── Verify OTP ───────────────────────────────────────────────
        app.MapPost("/account/verify-email", async (
            [FromForm] string email,
            [FromForm] string otp,
            OtpService otpService,
            UserManager<ApplicationUser> userManager) =>
        {
            if (!otpService.Validate(email, otp))
                return Results.Redirect(
                    $"/verify-email?email={Uri.EscapeDataString(email)}&error=invalid");

            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                return Results.Redirect("/register");

            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);

            return Results.Redirect("/login?registered=true");
        }).DisableAntiforgery();


        // ── Resend OTP ───────────────────────────────────────────────
        app.MapPost("/account/resend-otp", async (
            [FromForm] string email,
            OtpService otpService,
            EmailSender emailSender,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                return Results.Redirect("/register");

            try
            {
                var otp = otpService.Generate(email);
                await emailSender.SendOtpAsync(email, otp);
            }
            catch
            {
                // fail silently
            }

            return Results.Redirect(
                $"/verify-email?email={Uri.EscapeDataString(email)}&info=resent");
        }).DisableAntiforgery();
    }


    // ── CAPTCHA helper ───────────────────────────────────────────────
    private static async Task<bool> VerifyCaptchaAsync(string? token, string? secretKey)
    {
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(secretKey))
            return false;

        using var http = new HttpClient();
        var response = await http.PostAsync(
            "https://www.google.com/recaptcha/api/siteverify",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["secret"] = secretKey,
                ["response"] = token
            }));

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("success").GetBoolean();
    }
}