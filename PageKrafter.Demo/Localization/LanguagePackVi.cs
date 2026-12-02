namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for vi.</summary>
[LocalizePack]
public sealed class LanguagePackVi : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "vi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "Thư viện demo không có tệp video.",
        [PageKrafterDemoStrings.NoImageFiles] = "Thư viện demo không có tệp hình ảnh.",
        [PageKrafterDemoStrings.NoFiles] = "Thư viện demo không có tệp.",
        [PageKrafterDemoStrings.ChooseFile] = "Chọn tệp",
        [PageKrafterDemoStrings.ContentZone] = "Vùng nội dung",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Hiển thị các khối nội dung được gán cho một vùng CMS.",
        [PageKrafterDemoStrings.Zone] = "Vùng",
        [PageKrafterDemoStrings.ZoneHelp] = "Thêm và sắp xếp các khối nội dung của vùng trong CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Chọn một vùng…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Chọn một vùng cho khối này trong phần cài đặt.",
        [PageKrafterDemoStrings.ZoneBadge] = "Vùng: {0}",
        [PageKrafterDemoStrings.Callout] = "Khung chú thích",
        [PageKrafterDemoStrings.CalloutDescription] = "Một ghi chú nổi bật có thể chứa khối bất kỳ.",
        [PageKrafterDemoStrings.CalloutSlot] = "khung này",
        [PageKrafterDemoStrings.Title] = "Tiêu đề",
        [PageKrafterDemoStrings.Tone] = "Sắc thái",
        [PageKrafterDemoStrings.GoodToKnow] = "Nên biết",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Đặt khối bất kỳ vào đây. Kéo thêm từ bảng khối.</p>",
        [PageKrafterDemoStrings.Info] = "Thông tin",
        [PageKrafterDemoStrings.Success] = "Thành công",
        [PageKrafterDemoStrings.Warning] = "Cảnh báo",
        [PageKrafterDemoStrings.Danger] = "Nguy hiểm",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}