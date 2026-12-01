namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class Interview
{
    public long Id { get; set; }
    public long JobApplicationId { get; set; }
    public long InterviewerAccountId { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public required string Location { get; set; }
    public required string Status { get; set; }
    public string? Notes { get; set; }
    public string? Result { get; set; }
}
