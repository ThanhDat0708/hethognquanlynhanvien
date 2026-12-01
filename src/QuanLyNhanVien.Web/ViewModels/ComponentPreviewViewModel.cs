namespace QuanLyNhanVien.Web.ViewModels;

public sealed record ComponentExample(string Name, string Category, string Description);

public sealed record ComponentPreviewViewModel(
    string Area,
    string Search,
    string? State,
    bool Reset,
    bool ValidationError,
    IReadOnlyList<ComponentExample> Examples);

public sealed record UiStateViewModel(string Kind, string Title, string Description);
