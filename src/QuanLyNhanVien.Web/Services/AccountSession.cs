using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Web.Data;
using QuanLyNhanVien.Web.Data.Entities;

namespace QuanLyNhanVien.Web.Services;

internal sealed class AccountSession(PersonnelDbContext database) : CookieAuthenticationEvents
{
    private const string PasswordVersion = "password_version";

    public static bool TryGetAccountId(ClaimsPrincipal? user, out long id) =>
        long.TryParse(user?.FindFirstValue(ClaimTypes.NameIdentifier), out id) && id > 0;

    public static Task SignInAsync(HttpContext context, Account account)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, account.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, account.Username),
            new Claim(ClaimTypes.Role, account.Role),
            new Claim(PasswordVersion, Fingerprint(account.PasswordHash))
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        return context.SignInAsync(new ClaimsPrincipal(identity));
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var cancellation = context.HttpContext.RequestAborted;
        var user = context.Principal;
        if (user is not null && TryGetAccountId(user, out var id))
        {
            var account = await database.Accounts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellation);
            if (account is { IsActive: true } &&
                AccountRoles.HomePath(account.Role) is not null &&
                user.FindFirstValue(ClaimTypes.Role) == account.Role &&
                user.FindFirstValue(ClaimTypes.Name) == account.Username &&
                user.FindFirstValue(PasswordVersion) == Fingerprint(account.PasswordHash))
            {
                return;
            }
        }

        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync();
    }

    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }

    private static string Fingerprint(string passwordHash) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(passwordHash)));
}
