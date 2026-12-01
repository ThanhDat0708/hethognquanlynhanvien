namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class JobApplication
{
    public long Id { get; set; }
    public long ApplicantId { get; set; }
    public long JobPostingId { get; set; }
    public required string Status { get; set; }
    public bool IsActive { get; set; }
    public string? CoverLetter { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public required string CvStorageKey { get; set; }
    public DateTime AppliedAt { get; set; }
    public long? AcceptedEmployeeId { get; set; }
}
