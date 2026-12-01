namespace QuanLyNhanVien.Web.Data.Entities;

public sealed class CompanyForm
{
    public long Id { get; set; }
    public required string Code { get; set; }
    public int Version { get; set; }
    public required string Name { get; set; }
    public string? Keywords { get; set; }
    public string? Description { get; set; }
    public required string FileStorageKey { get; set; }
    public required string OriginalFileName { get; set; }
    public bool IsActive { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}
