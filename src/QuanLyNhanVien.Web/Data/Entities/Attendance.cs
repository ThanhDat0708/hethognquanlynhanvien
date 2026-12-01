namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class Attendance
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public DateOnly WorkDate { get; set; }
    public DateTime? CheckInAt { get; set; }
    public DateTime? CheckOutAt { get; set; }
    public string? AdjustmentReason { get; set; }
    public int OvertimeMinutes { get; set; }
    public string? OvertimeStatus { get; set; }
    public long? OvertimeReviewedByAccountId { get; set; }
    public DateTime? OvertimeReviewedAt { get; set; }
}
