using BepThanBBQ.Web.Constants;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Data.Seed;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Services.Implementations;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'DefaultConnection'.");

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient("Gemini", client => client.Timeout = TimeSpan.FromSeconds(25));
builder.Services.AddHttpClient("SePay", client => client.Timeout = TimeSpan.FromSeconds(20))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddHostedService<SePayReconciliationService>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("chat", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 12, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
builder.Services.AddResponseCompression(options => options.EnableForHttps = true);
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;

        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Name = "BepThanBBQ.Auth";
});

// Select the authentication session by MVC area, not by the currently logged-in user.
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = AppAuthentication.ByArea;
    options.DefaultChallengeScheme = AppAuthentication.ByArea;
    options.DefaultForbidScheme = AppAuthentication.ByArea;
})
.AddPolicyScheme(AppAuthentication.ByArea, "Customer or Admin", options =>
{
    options.ForwardDefaultSelector = context =>
        string.Equals(context.Request.RouteValues["area"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase)
            ? AppAuthentication.AdminCookie
            : IdentityConstants.ApplicationScheme;
})
.AddCookie(AppAuthentication.AdminCookie, options =>
{
    options.LoginPath = "/Admin/Auth/Login";
    options.AccessDeniedPath = "/Admin/Auth/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(12);
    options.SlidingExpiration = true;
    options.Cookie.Name = "BepThanBBQ.Admin.Auth";
    options.Cookie.Path = "/"; // Distinct cookie name; also supports lowercase /admin URLs.
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Events.OnValidatePrincipal = async context =>
    {
        var services = context.HttpContext.RequestServices;
        var manager = services.GetRequiredService<SignInManager<ApplicationUser>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await manager.ValidateSecurityStampAsync(context.Principal);
        if (user is null || !user.IsActive || await userManager.IsLockedOutAsync(user) ||
            !(await userManager.IsInRoleAsync(user, AppRoles.Admin) || await userManager.IsInRoleAsync(user, AppRoles.Staff)))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(AppAuthentication.AdminCookie);
            return;
        }
        // Refresh roles for this request so a changed staff role takes effect immediately.
        context.ReplacePrincipal(await manager.CreateUserPrincipalAsync(user));
    };
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(7);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "BepThanBBQ.Session";
});

builder.Services.AddScoped<ISettingService, SettingService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IPromotionService, PromotionService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

var app = builder.Build();

if (!EF.IsDesignTime)
{
    await DbInitializer.SeedAsync(app.Services);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=()";
    await next();
});

// Avoid response rewriting conflicts with Visual Studio Browser Link in Development.
if (!app.Environment.IsDevelopment())
{
    app.UseResponseCompression();
}
app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
