using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SCC_SNAP_Track;
using SCC_SNAP_Track.Components;
using SCC_SNAP_Track.Data;
using SCC_SNAP_Track.Models;
using SCC_SNAP_Track.EndPoints;
using SCC_SNAP_Track.Services;

var builder = WebApplication.CreateBuilder(args);

// ── QuestPDF license (required once at startup) ──────────────
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 🆕 Raise the SignalR message size limit — the default (32 KB) is too small
// for the base64 camera photo payload sent from Time In/Out (webcam JPEGs
// routinely exceed this), which was silently failing to reach the server
// and left the video element stuck on a black/stopped frame.
builder.Services.Configure<Microsoft.AspNetCore.SignalR.HubOptions>(options =>
{
    options.MaximumReceiveMessageSize = 10 * 1024 * 1024; // 10 MB
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration
               .GetConnectionString("SNAP_TrackContextConnection")));

// ── OTP + Email services ─────────────────────────────────────
builder.Services.AddSingleton<OtpService>();
builder.Services.AddScoped<EmailSender>();

builder.Services.AddScoped<SCC_SNAP_Track.Services.DtrPdfService>();

builder.Services.AddScoped<ProgramSettingsService>();
builder.Services.AddScoped<AttendanceHistoryPdfService>();
builder.Services.AddScoped<ReportPdfService>();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration
               .GetConnectionString("SNAP_TrackContextConnection")),
    lifetime: ServiceLifetime.Scoped);

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true; // ← changed to true
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
});

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// ── Seed Roles, Lookup Tables, and Admin User ────────────────
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
                           .GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider
                           .GetRequiredService<UserManager<ApplicationUser>>();
    var dbContext = scope.ServiceProvider
                           .GetRequiredService<AppDbContext>();

    string[] roles = ["Admin", "Dean", "Coordinator", "Supervisor", "Student"];
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    await LookupSeeder.SeedAsync(dbContext);

    var adminEmail = app.Configuration["AdminSeed:Email"];
    var adminPassword = app.Configuration["AdminSeed:Password"];

    if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
    {
        app.Logger.LogWarning(
            "AdminSeed:Email or AdminSeed:Password is not configured. " +
            "Skipping admin user seeding. Set these via User Secrets " +
            "(local) or environment variables (production).");
    }
    else
    {
        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                Role = "Admin",
                EmailConfirmed = true // admin skips OTP — always confirmed
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");

                dbContext.AdminProfiles.Add(new AdminProfile
                {
                    UserId = adminUser.Id,
                    FirstName = "System",
                    LastName = "Admin",
                    Email = adminEmail,
                    ContactNo = string.Empty
                });

                await dbContext.SaveChangesAsync();
            }
            else
            {
                app.Logger.LogError(
                    "Failed to seed admin user: {Errors}",
                    string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}

// ── Endpoints ────────────────────────────────────────────────
app.MapLoginEndpoint();
app.MapRegisterEndpoint();

// ── DB Warmup ────────────────────────────────────────────────
using (var warmupScope = app.Services.CreateScope())
{
    try
    {
        var dbFactory = warmupScope.ServiceProvider
            .GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Database.ExecuteSqlRawAsync("SELECT 1");
        app.Logger.LogInformation("DB warmup successful.");
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning("DB warmup failed (non-fatal): {Message}", ex.Message);
    }
}

app.Run();