using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVien.Web.Services;
using QuanLyNhanVien.Web.ViewModels;

namespace QuanLyNhanVien.Web.Controllers;

[Authorize(Roles = AccountRoles.Admin)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("quan-tri/{catalog:regex(^(phong-ban|chuc-vu)$)}")]
public sealed class OrganizationController(OrganizationService organization) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index([FromRoute] string catalog, [FromQuery] string? q,
        [FromQuery] bool? active, [FromQuery] int page = 1)
    {
        if (q?.Length > 100)
        {
            ModelState.AddModelError("q", "Từ khóa có tối đa 100 ký tự.");
            Response.StatusCode = StatusCodes.Status400BadRequest;
            q = q[..100];
        }

        return View(await organization.ListAsync(catalog, q, active, page, HttpContext.RequestAborted));
    }

    [HttpGet("them")]
    public Task<IActionResult> Create([FromRoute] string catalog) => RenderForm(catalog, null, new OrganizationForm());

    [HttpPost("them")]
    public Task<IActionResult> Create([FromRoute] string catalog, [FromForm, Bind(Prefix = "Form")] OrganizationForm input) =>
        Save(catalog, null, input);

    [HttpGet("{id:long:min(1)}/sua")]
    public async Task<IActionResult> Edit([FromRoute] string catalog, [FromRoute] long id)
    {
        var input = await organization.GetFormAsync(catalog, id, HttpContext.RequestAborted);
        return input is null ? NotFound() : await RenderForm(catalog, id, input);
    }

    [HttpPost("{id:long:min(1)}/sua")]
    public Task<IActionResult> Edit([FromRoute] string catalog, [FromRoute] long id,
        [FromForm, Bind(Prefix = "Form")] OrganizationForm input) =>
        Save(catalog, id, input);

    [HttpGet("{id:long:min(1)}/xoa")]
    public async Task<IActionResult> ConfirmDelete([FromRoute] string catalog, [FromRoute] long id)
    {
        var item = await organization.FindAsync(catalog, id, HttpContext.RequestAborted);
        return item is null ? NotFound() : View(new OrganizationDelete(catalog, item));
    }

    [HttpPost("{id:long:min(1)}/xoa")]
    public async Task<IActionResult> Delete([FromRoute] string catalog, [FromRoute] long id)
    {
        var result = await organization.DeleteAsync(catalog, id, HttpContext.RequestAborted);
        if (result == OrganizationResult.InUse)
        {
            var item = await organization.FindAsync(catalog, id, HttpContext.RequestAborted);
            if (item is null)
            {
                return NotFound();
            }
            Response.StatusCode = StatusCodes.Status409Conflict;
            ModelState.AddModelError("", "Mục này đang được nhân viên hoặc tin tuyển dụng sử dụng. Có thể chuyển sang ngừng hoạt động.");
            return View(nameof(ConfirmDelete), new OrganizationDelete(catalog, item));
        }
        if (result == OrganizationResult.Missing)
        {
            return NotFound();
        }

        TempData["OrganizationNotice"] = "Đã xóa.";
        return RedirectToAction(nameof(Index), new { catalog });
    }

    private async Task<IActionResult> Save(string catalog, long? id, OrganizationForm input)
    {
        decimal allowance = 0;
        if (!OrganizationService.IsDepartment(catalog) && !input.TryGetAllowance(out allowance))
        {
            ModelState.AddModelError("Form.DefaultAllowance", "Nhập số tiền không âm, tối đa 17 chữ số trước dấu thập phân và 2 chữ số sau dấu thập phân.");
        }

        if (!ModelState.IsValid)
        {
            return await RenderForm(catalog, id, input);
        }

        var result = await organization.SaveAsync(catalog, id, input, allowance, HttpContext.RequestAborted);
        switch (result)
        {
            case OrganizationResult.Saved:
                TempData["OrganizationNotice"] = id.HasValue ? "Đã lưu thay đổi." : "Đã thêm mới.";
                return RedirectToAction(nameof(Index), new { catalog });
            case OrganizationResult.Missing:
                return NotFound();
            case OrganizationResult.DuplicateCode:
                ModelState.AddModelError("Form.Code", "Mã này đã được sử dụng.");
                break;
            case OrganizationResult.InvalidManager:
                ModelState.AddModelError("Form.ManagerEmployeeId", "Trưởng phòng phải là nhân viên thuộc phòng ban này.");
                break;
            default:
                Response.StatusCode = StatusCodes.Status409Conflict;
                ModelState.AddModelError("", "Dữ liệu vừa thay đổi. Vui lòng tải lại trang trước khi lưu.");
                break;
        }

        return await RenderForm(catalog, id, input);
    }

    private async Task<IActionResult> RenderForm(string catalog, long? id, OrganizationForm input)
    {
        var managers = OrganizationService.IsDepartment(catalog) && id.HasValue
            ? await organization.ManagersAsync(id.Value, HttpContext.RequestAborted)
            : [];
        return View("Edit", new OrganizationEdit(catalog, id, input, managers));
    }
}
