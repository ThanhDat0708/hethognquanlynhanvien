using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace QuanLyNhanVien.Web.ViewModels;

public sealed class OrganizationRow
{
    public long Id { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public bool IsActive { get; init; }
    public string? Manager { get; init; }
    public decimal? DefaultAllowance { get; init; }
}

public sealed record OrganizationList(string Catalog, string Search, bool? Active, int Page, int Pages, int Total,
    IReadOnlyList<OrganizationRow> Rows);

public sealed record ManagerOption(long Id, string Label);

public sealed class OrganizationForm
{
    [Display(Name = "Mã")]
    [Required(ErrorMessage = "Nhập mã.")]
    [StringLength(32, ErrorMessage = "Mã có tối đa 32 ký tự.")]
    public string Code { get; set; } = "";

    [Display(Name = "Tên")]
    [Required(ErrorMessage = "Nhập tên.")]
    [StringLength(150, ErrorMessage = "Tên có tối đa 150 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Trưởng phòng")]
    public long? ManagerEmployeeId { get; set; }

    [Display(Name = "Phụ cấp mặc định")]
    [StringLength(21, ErrorMessage = "Phụ cấp vượt quá độ dài cho phép.")]
    public string? DefaultAllowance { get; set; } = "0";

    public bool TryGetAllowance(out decimal amount) =>
        decimal.TryParse(DefaultAllowance?.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out amount) &&
        amount <= 99999999999999999.99m && decimal.Round(amount, 2) == amount;
}

public sealed record OrganizationEdit(string Catalog, long? Id, OrganizationForm Form,
    IReadOnlyList<ManagerOption> Managers);

public sealed record OrganizationDelete(string Catalog, OrganizationRow Row);
