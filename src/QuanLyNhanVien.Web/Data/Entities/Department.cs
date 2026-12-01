namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class Department
{
    public long Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public long? ManagerEmployeeId { get; set; }
    public bool IsActive { get; set; }
}
