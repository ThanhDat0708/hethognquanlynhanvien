namespace QuanLyNhanVien.Web.DTOs;

public sealed class DatabaseServerInfo
{
    public required string ServerVersion { get; init; }
    public int Port { get; init; }
}
