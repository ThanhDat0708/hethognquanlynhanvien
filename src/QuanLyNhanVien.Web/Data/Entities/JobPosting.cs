namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class JobPosting
{
    public long Id { get; set; }
    public long DepartmentId { get; set; }
    public long PositionId { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Status { get; set; }
    public DateTime ApplicationDeadline { get; set; }
    public DateTime? PublishedAt { get; set; }
}
