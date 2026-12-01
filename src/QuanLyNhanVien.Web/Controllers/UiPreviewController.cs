using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVien.Web.ViewModels;

namespace QuanLyNhanVien.Web.Controllers;

[Route("ui")]
public sealed class UiPreviewController(IWebHostEnvironment environment) : Controller
{
    private static readonly ComponentExample[] Examples =
    [
        new("Điều hướng", "Bố cục", "Header và sidebar dùng chung theo từng khu vực."),
        new("Bảng dữ liệu", "Dữ liệu", "Bảng có tiêu đề cột và cuộn trong vùng riêng ở màn hình hẹp."),
        new("Biểu mẫu", "Nhập liệu", "Trường có nhãn, hướng dẫn và lỗi hiển thị tại chỗ."),
        new("Hộp thoại", "Tương tác", "Xác nhận đặt lại bộ lọc và trả focus về đúng vị trí."),
        new("Thông báo", "Phản hồi", "Xác nhận thao tác thành công và cho phép đóng."),
        new("Trạng thái trang", "Phản hồi", "Hiển thị khi đang tải, không có kết quả hoặc gặp lỗi.")
    ];

    [HttpGet("admin")]
    public IActionResult Admin() => Workspace("admin");

    [HttpGet("employee")]
    public IActionResult Employee() => Workspace("employee");

    [HttpGet("{workspace:regex(^(admin|employee)$)}/components")]
    public IActionResult Components(string workspace, [FromQuery(Name = "q")] string? search,
        string? state, bool reset = false)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        search = search?.Trim() ?? "";
        var validationError = search.Length > 60;
        if (validationError)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
        }

        var matches = validationError ? [] : Examples.Where(item =>
            item.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
            item.Category.Contains(search, StringComparison.CurrentCultureIgnoreCase)).ToArray();

        return View(new ComponentPreviewViewModel(workspace, search, state, reset, validationError, matches));
    }

    private IActionResult Workspace(string area) => environment.IsDevelopment()
        ? View("Workspace", area)
        : NotFound();
}
