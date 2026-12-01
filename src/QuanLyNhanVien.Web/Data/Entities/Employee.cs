namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class Employee
{
    public long Id { get; set; }
    public long AccountId { get; set; }
    public long DepartmentId { get; set; }
    public long PositionId { get; set; }
    public required string Code { get; set; }
    public required string FullName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? IdentityNumber { get; set; }
    public string? PhotoStorageKey { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? InsuranceNumber { get; set; }
    public string? TaxCode { get; set; }
    public DateOnly HiredOn { get; set; }
    public DateOnly? TerminatedOn { get; set; }
}
