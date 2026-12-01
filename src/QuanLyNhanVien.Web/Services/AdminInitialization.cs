using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using QuanLyNhanVien.Web.ViewModels;

namespace QuanLyNhanVien.Web.Services;

internal static class AdminInitialization
{
    public static async Task<int> RunAsync(IServiceProvider services, string username, string email)
    {
        if (!Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Truyền mật khẩu qua đầu vào chuẩn. Xem hướng dẫn trong README.");
            return 2;
        }

        Console.InputEncoding = System.Text.Encoding.UTF8;
        var password = await Console.In.ReadLineAsync() ?? "";
        var input = new RegistrationForm
        {
            FullName = "Quản trị hệ thống",
            Username = username,
            Email = email,
            Password = password,
            ConfirmPassword = password
        };
        if (!Validator.TryValidateObject(input, new ValidationContext(input), null, true))
        {
            Console.Error.WriteLine("Kiểm tra tên đăng nhập, email và độ dài mật khẩu (12–128 ký tự).");
            return 2;
        }

        await using var scope = services.CreateAsyncScope();
        try
        {
            var accounts = scope.ServiceProvider.GetRequiredService<AccountService>();
            if (await accounts.InitializeAdminAsync(input.Username, input.Email, input.Password))
            {
                Console.WriteLine("Đã tạo tài khoản ADMIN.");
                return 0;
            }

            Console.Error.WriteLine("Không thể khởi tạo ADMIN. Kiểm tra tài khoản đã có và thử lại nếu đang có lần khởi tạo khác.");
            return 1;
        }
        catch (Exception exception) when (exception is MySqlException or DbUpdateException or
            InvalidOperationException or ArgumentException)
        {
            Console.Error.WriteLine("Không thể ghi vào MariaDB. Kiểm tra cấu hình và migration.");
            return 1;
        }
    }
}
