namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class ActivityLog
{
    public long Id { get; set; }
    public long? ActorAccountId { get; set; }
    public required string Action { get; set; }
    public required string TargetType { get; set; }
    public string? TargetId { get; set; }
    public required string Source { get; set; }
    public required string Outcome { get; set; }
    public string? ChangedFields { get; set; }
    public DateTime OccurredAt { get; set; }
}
