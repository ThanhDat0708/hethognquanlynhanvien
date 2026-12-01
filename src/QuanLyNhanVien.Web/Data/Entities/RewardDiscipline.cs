namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class RewardDiscipline
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public required string Kind { get; set; }
    public required string Reason { get; set; }
    public DateOnly Period { get; set; }
    public decimal? RewardAmount { get; set; }
    public decimal? DeductionAmount { get; set; }
    public required string Status { get; set; }
    public long? ReviewedByAccountId { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
