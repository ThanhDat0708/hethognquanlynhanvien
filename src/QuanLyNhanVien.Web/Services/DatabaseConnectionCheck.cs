using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Web.DTOs;

namespace QuanLyNhanVien.Web.Services;

internal static class DatabaseConnectionCheck
{
    public static async Task<int> RunAsync(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.Error.WriteLine("Thiếu cấu hình ConnectionStrings:MariaDb.");
            return 2;
        }

        try
        {
            var options = new DbContextOptionsBuilder()
                .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
                .Options;
            await using var context = new DbContext(options);
            var server = await context.Database.SqlQuery<DatabaseServerInfo>(
                $"SELECT VERSION() AS ServerVersion, CAST(@@port AS SIGNED) AS Port").SingleAsync();

            if (!server.ServerVersion.Contains("MariaDB", StringComparison.OrdinalIgnoreCase))
            {
                Console.Error.WriteLine("Máy chủ đã kết nối không phải MariaDB.");
                return 1;
            }

            Console.WriteLine($"MariaDB OK | {server.ServerVersion} | TCP {server.Port}");
            return 0;
        }
        catch (Exception ex) when (ex is System.Data.Common.DbException or ArgumentException
            or InvalidOperationException or NotSupportedException or TimeoutException or FormatException)
        {
            Console.Error.WriteLine("Kiểm tra MariaDB thất bại. Kiểm tra dịch vụ, cổng và thông tin kết nối.");
            return 1;
        }
    }
}
