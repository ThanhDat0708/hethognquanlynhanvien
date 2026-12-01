namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class Applicant
{
    public long Id { get; set; }
    public long AccountId { get; set; }
    public required string FullName { get; set; }
    public string? Phone { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? CvStorageKey { get; set; }
}
