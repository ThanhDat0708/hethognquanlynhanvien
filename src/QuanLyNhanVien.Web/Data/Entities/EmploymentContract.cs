namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class EmploymentContract
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public required string Code { get; set; }
    public required string ContractType { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public DateOnly? TerminatedOn { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal Allowance { get; set; }
    public string? FileStorageKey { get; set; }
}
