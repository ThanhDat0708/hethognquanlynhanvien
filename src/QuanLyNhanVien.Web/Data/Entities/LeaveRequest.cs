namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class LeaveRequest
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public required string LeaveType { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public required string Reason { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public long? ReviewedByAccountId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }
}
