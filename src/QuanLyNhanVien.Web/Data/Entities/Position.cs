namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class Position
{
    public long Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public decimal DefaultAllowance { get; set; }
    public bool IsActive { get; set; }
}
