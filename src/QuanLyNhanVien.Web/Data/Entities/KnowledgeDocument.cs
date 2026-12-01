namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class KnowledgeDocument
{
    public long Id { get; set; }
    public required string Code { get; set; }
    public int Version { get; set; }
    public required string Category { get; set; }
    public required string Title { get; set; }
    public string? Content { get; set; }
    public string? ExtractedText { get; set; }
    public string? FileStorageKey { get; set; }
    public required string ProcessingStatus { get; set; }
    public bool IsActive { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}
