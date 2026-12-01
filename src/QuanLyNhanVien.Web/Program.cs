using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Web.Data;
using QuanLyNhanVien.Web.Data.Entities;
using QuanLyNhanVien.Web.Services;

var checkDatabase = args is ["--check-db"];
var initializeAdmin = args.FirstOrDefault() == "--init-admin";
if (initializeAdmin && args.Length != 3)
{
    Console.Error.WriteLine("Cách dùng: --init-admin <tên-đăng-nhập> <email>");
    return 2;
}

var builder = WebApplication.CreateBuilder(checkDatabase || initializeAdmin ? Array.Empty<string>() : args);

if (checkDatabase)
{
    return await DatabaseConnectionCheck.RunAsync(builder.Configuration.GetConnectionString("MariaDb"));
}

builder.Services.AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<OrganizationService>();
builder.Services.AddScoped<AccountSession>();
builder.Services.AddScoped<IPasswordHasher<Account>, PasswordHasher<Account>>();
var cookieSecurity = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = cookieSecurity);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "QuanLyNhanVien.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = cookieSecurity;
    options.LoginPath = "/dang-nhap";
    options.EventsType = typeof(AccountSession);
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = false;
});
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => LimitByAddress(context, 12));
    options.AddPolicy("registration", context => LimitByAddress(context, 6));
});
builder.Services.AddDbContext<PersonnelDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MariaDb"),
        new MariaDbServerVersion(new Version(10, 4, 32))));

var app = builder.Build();
if (initializeAdmin)
{
    return await AdminInitialization.RunAsync(app.Services, args[1], args[2]);
}

app.UseStatusCodePagesWithReExecute("/loi/{0}");
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
await app.RunAsync();
return 0;

static RateLimitPartition<string> LimitByAddress(HttpContext context, int attempts) =>
    RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = attempts, Window = TimeSpan.FromMinutes(1) });
