namespace QuanLyNhanVien.Web.Services;

public static class AccountRoles
{
    public const string Admin = "ADMIN";
    public const string Employee = "EMPLOYEE";
    public const string Applicant = "APPLICANT";

    public static string? HomePath(string? role) => role switch
    {
        Admin => "/quan-tri",
        Employee => "/nhan-vien",
        Applicant => "/ung-vien",
        _ => null
    };
}
