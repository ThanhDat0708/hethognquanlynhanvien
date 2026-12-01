namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class NotificationRecipient
{
    public long NotificationId { get; set; }
    public long RecipientAccountId { get; set; }
    public DateTime? ReadAt { get; set; }
}
