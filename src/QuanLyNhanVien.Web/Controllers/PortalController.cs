using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Web.Data;
using QuanLyNhanVien.Web.Services;
using QuanLyNhanVien.Web.ViewModels;

namespace QuanLyNhanVien.Web.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PortalController(PersonnelDbContext database) : Controller
{
    [Authorize(Roles = AccountRoles.Admin), HttpGet("/quan-tri")]
    public IActionResult Admin() => Portal("Khu vực quản trị", "_AdminLayout");

    [Authorize(Roles = AccountRoles.Employee), HttpGet("/nhan-vien")]
    public async Task<IActionResult> Employee(CancellationToken cancellation)
    {
        if (!AccountSession.TryGetAccountId(User, out var id))
        {
            return Challenge();
        }

        var fullName = await database.Employees.Where(x => x.AccountId == id)
            .Select(x => x.FullName).SingleOrDefaultAsync(cancellation);
        return Portal("Khu vực nhân viên", "_EmployeeLayout", fullName);
    }

    [Authorize(Roles = AccountRoles.Applicant), HttpGet("/ung-vien")]
    public async Task<IActionResult> Applicant(CancellationToken cancellation)
    {
        if (!AccountSession.TryGetAccountId(User, out var id))
        {
            return Challenge();
        }

        var fullName = await database.Applicants.Where(x => x.AccountId == id)
            .Select(x => x.FullName).SingleOrDefaultAsync(cancellation);
        return Portal("Khu vực ứng viên", "_PublicLayout", fullName);
    }

    private ViewResult Portal(string title, string layout, string? fullName = null) =>
        View("Index", new PortalViewModel(User.Identity!.Name!, fullName, title, layout));
}
