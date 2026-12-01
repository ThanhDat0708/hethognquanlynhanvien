namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class AiChatMessage
{
    public long Id { get; set; }
    public long AccountId { get; set; }
    public Guid SessionId { get; set; }
    public required string MessageRole { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
}
