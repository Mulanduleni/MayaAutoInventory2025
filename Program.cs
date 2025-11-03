using System.IO;
using MayaAutoInventory.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// ---- DB: read from appsettings.* OR env (ConnectionStrings__DefaultConnection)
var defaultConn =
    builder.Configuration.GetConnectionString("DefaultConnection") ??
    Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

if (string.IsNullOrWhiteSpace(defaultConn))
{
    throw new InvalidOperationException(
        "No DefaultConnection configured. Set it in appsettings.* or as env var ConnectionStrings__DefaultConnection."
    );
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(defaultConn));

// ---- MVC + HttpContextAccessor
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// ---- Forwarded headers (trust Nginx on same box)
builder.Services.Configure<ForwardedHeadersOptions>(opts =>
{
    opts.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    opts.KnownNetworks.Clear();
    opts.KnownProxies.Clear();
    opts.RequireHeaderSymmetry = false;
});

// ---- Session (secure cookies over HTTPS; proxy-friendly)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.Name = ".MayaAuto.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
    options.Cookie.SameSite = SameSiteMode.None;             // behind proxy
    options.Cookie.IsEssential = true;
});

// ---- DataProtection keys (persist within app folder; override via DP_KEYS_PATH)
var keysPath = Environment.GetEnvironmentVariable("DP_KEYS_PATH");
if (string.IsNullOrWhiteSpace(keysPath))
{
    keysPath = Path.Combine(builder.Environment.ContentRootPath, "keys");
}
Directory.CreateDirectory(keysPath);

builder.Services
    .AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
    .SetApplicationName("MayaAutoInventory");

var app = builder.Build();

// ---- Error handling / HSTS
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ---- Middleware order
app.UseForwardedHeaders(); // trust Nginx proto/remote IP
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseCookiePolicy(new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.None,
    Secure = CookieSecurePolicy.Always
});

app.UseSession();
// app.UseAuthentication(); // add later if needed
app.UseAuthorization();

// ---- Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
