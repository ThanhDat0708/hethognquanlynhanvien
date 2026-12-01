using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QuanLyNhanVien.Web.Services;
using QuanLyNhanVien.Web.ViewModels;

namespace QuanLyNhanVien.Web.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AccountController(AccountService accounts) : Controller
{
    [AllowAnonymous, HttpGet("/dang-nhap")]
    public IActionResult Login() => SignedIn() ? RedirectToAction(nameof(Home)) : View(new LoginForm());

    [AllowAnonymous, HttpPost("/dang-nhap"), EnableRateLimiting("login")]
    public async Task<IActionResult> Login([FromForm] LoginForm input, CancellationToken cancellation)
    {
        if (SignedIn())
        {
            return RedirectToAction(nameof(Home));
        }

        if (ModelState.IsValid)
        {
            var account = await accounts.AuthenticateAsync(input, cancellation);
            if (account is not null)
            {
                await AccountSession.SignInAsync(HttpContext, account);
                return LocalRedirect(AccountRoles.HomePath(account.Role)!);
            }

            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
        }

        return View(input);
    }

    [AllowAnonymous, HttpGet("/dang-ky")]
    public IActionResult Register() => SignedIn() ? RedirectToAction(nameof(Home)) : View(new RegistrationForm());

    [AllowAnonymous, HttpPost("/dang-ky"), EnableRateLimiting("registration")]
    public async Task<IActionResult> Register([FromForm] RegistrationForm input, CancellationToken cancellation)
    {
        if (SignedIn())
        {
            return RedirectToAction(nameof(Home));
        }

        if (ModelState.IsValid)
        {
            var account = await accounts.RegisterApplicantAsync(input, cancellation);
            if (account is not null)
            {
                await AccountSession.SignInAsync(HttpContext, account);
                return LocalRedirect(AccountRoles.HomePath(AccountRoles.Applicant)!);
            }

            ModelState.AddModelError("", "Tên đăng nhập hoặc email đã được sử dụng.");
        }

        return View(input);
    }

    [HttpGet("/tai-khoan")]
    public IActionResult Home()
    {
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        return AccountRoles.HomePath(role) is { } path ? LocalRedirect(path) : Forbid();
    }

    [HttpPost("/dang-xuat")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    [HttpGet("/tai-khoan/doi-mat-khau")]
    public IActionResult ChangePassword() => View(new ChangePasswordForm());

    [HttpPost("/tai-khoan/doi-mat-khau"), EnableRateLimiting("login")]
    public async Task<IActionResult> ChangePassword([FromForm] ChangePasswordForm input, CancellationToken cancellation)
    {
        if (!AccountSession.TryGetAccountId(User, out var id))
        {
            return Challenge();
        }

        if (ModelState.IsValid)
        {
            var account = await accounts.ChangePasswordAsync(id, input, cancellation);
            if (account is not null)
            {
                await AccountSession.SignInAsync(HttpContext, account);
                TempData["AccountNotice"] = "Đã đổi mật khẩu.";
                return RedirectToAction(nameof(ChangePassword));
            }

            ModelState.AddModelError(nameof(input.CurrentPassword), "Không thể đổi mật khẩu. Kiểm tra mật khẩu hiện tại.");
        }

        return View(input);
    }

    private bool SignedIn() => User.Identity?.IsAuthenticated == true;
}
