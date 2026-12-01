using System.ComponentModel.DataAnnotations;

namespace QuanLyNhanVien.Web.ViewModels;

public sealed class LoginForm
{
    [Display(Name = "Tên đăng nhập")]
    [Required(ErrorMessage = "Nhập tên đăng nhập.")]
    [StringLength(100, ErrorMessage = "Tên đăng nhập có tối đa 100 ký tự.")]
    public string Username { get; set; } = "";

    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Nhập mật khẩu.")]
    [StringLength(128, ErrorMessage = "Mật khẩu có tối đa 128 ký tự.")]
    public string Password { get; set; } = "";
}

public sealed class RegistrationForm
{
    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Nhập họ và tên.")]
    [StringLength(150, ErrorMessage = "Họ và tên có tối đa 150 ký tự.")]
    public string FullName { get; set; } = "";

    [Display(Name = "Tên đăng nhập")]
    [Required(ErrorMessage = "Nhập tên đăng nhập.")]
    [RegularExpression(@"[a-zA-Z0-9._-]{3,100}", ErrorMessage = "Dùng 3–100 chữ cái không dấu, chữ số, dấu chấm, gạch dưới hoặc gạch nối.")]
    public string Username { get; set; } = "";

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Nhập email.")]
    [StringLength(254, ErrorMessage = "Email có tối đa 254 ký tự.")]
    [EmailAddress(ErrorMessage = "Email chưa đúng định dạng.")]
    public string Email { get; set; } = "";

    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Nhập mật khẩu.")]
    [StringLength(128, MinimumLength = 12, ErrorMessage = "Mật khẩu cần từ 12 đến 128 ký tự.")]
    public string Password { get; set; } = "";

    [Display(Name = "Nhập lại mật khẩu")]
    [Required(ErrorMessage = "Nhập lại mật khẩu.")]
    [Compare(nameof(Password), ErrorMessage = "Hai mật khẩu chưa khớp.")]
    public string ConfirmPassword { get; set; } = "";
}

public sealed class ChangePasswordForm
{
    [Display(Name = "Mật khẩu hiện tại")]
    [Required(ErrorMessage = "Nhập mật khẩu hiện tại.")]
    [StringLength(128, ErrorMessage = "Mật khẩu có tối đa 128 ký tự.")]
    public string CurrentPassword { get; set; } = "";

    [Display(Name = "Mật khẩu mới")]
    [Required(ErrorMessage = "Nhập mật khẩu mới.")]
    [StringLength(128, MinimumLength = 12, ErrorMessage = "Mật khẩu mới cần từ 12 đến 128 ký tự.")]
    public string NewPassword { get; set; } = "";

    [Display(Name = "Nhập lại mật khẩu mới")]
    [Required(ErrorMessage = "Nhập lại mật khẩu mới.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Hai mật khẩu chưa khớp.")]
    public string ConfirmPassword { get; set; } = "";
}

public sealed record PortalViewModel(string Username, string? FullName, string Title, string? Layout);
