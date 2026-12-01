namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class Payroll
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public DateOnly Period { get; set; }
    public required string Status { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal Allowance { get; set; }
    public decimal PaidLeaveDays { get; set; }
    public decimal WorkDays { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal RewardAmount { get; set; }
    public decimal InsuranceAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DeductionAmount { get; set; }
    public decimal NetPay { get; set; }
    public DateTime? FinalizedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
