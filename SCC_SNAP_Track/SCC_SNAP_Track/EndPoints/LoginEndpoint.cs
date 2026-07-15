using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SCC_SNAP_Track.Models;

namespace SCC_SNAP_Track.EndPoints;

public static class LoginEndpoint
{
    public static void MapLoginEndpoint(this WebApplication app)
    {
        app.MapPost("/account/login", async (
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] bool? rememberMe,
            [FromForm] string? returnUrl,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager) =>
        {
            var result = await signInManager.PasswordSignInAsync(
                email,
                password,
                rememberMe ?? false,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await userManager.FindByEmailAsync(email);
                var roles = user != null
                    ? await userManager.GetRolesAsync(user)
                    : [];

                var redirect = roles switch
                {
                    var r when r.Contains("Admin") => "/admin/dashboard",
                    var r when r.Contains("Dean") => "/dean/dashboard",
                    var r when r.Contains("Coordinator") => "/coordinator/dashboard",
                    var r when r.Contains("Supervisor") => "/supervisor/dashboard",
                    var r when r.Contains("Student") => "/student/dashboard",
                    _ => "/dashboard"
                };

                return Results.Redirect(redirect);
            }

            // ── Email not yet verified ───────────────────────────────
            if (result.IsNotAllowed)
                return Results.Redirect(
                    $"/login?error=notconfirmed&email={Uri.EscapeDataString(email)}");

            if (result.IsLockedOut)
                return Results.Redirect("/login?error=locked");

            return Results.Redirect("/login?error=invalid");
        }).DisableAntiforgery();

        app.MapPost("/account/logout", async (
            SignInManager<ApplicationUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Redirect("/login");
        }).DisableAntiforgery();
    }
}