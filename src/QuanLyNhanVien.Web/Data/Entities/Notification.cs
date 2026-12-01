namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class Notification
{
    public long Id { get; set; }
    public long? CreatedByAccountId { get; set; }
    public string? EventKey { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    public DateTime CreatedAt { get; set; }
}
