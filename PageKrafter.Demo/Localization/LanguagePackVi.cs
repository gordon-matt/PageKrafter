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
        [PageKrafterDemoStrings.PageBuilder] = "Trình tạo trang",
        [PageKrafterDemoStrings.EmailBuilder] = "Trình tạo email",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Trình tạo trang · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Trình tạo email · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Xem trước · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Kéo khối hoặc mẫu phần vào trang, rồi bấm một khối để sửa. Nhóm <strong>{0}</strong> hiện khối vùng nội dung do máy chủ định nghĩa, và <strong>{1}</strong> chứa khung chú thích được viết dưới dạng thành phần Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Các khối đó được kết xuất thành bảng với kiểu nội tuyến, nên kết quả hoạt động trong ứng dụng email. Khối chỉ dùng cho web không có trong bảng khối.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Mở trang đã lưu",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Mở email đã lưu",
        [PageKrafterDemoStrings.SavedAt] = "Đã lưu lúc {0}",
        [PageKrafterDemoStrings.Saved] = "Đã lưu.",
        [PageKrafterDemoStrings.DemoPages] = "Trang demo",
        [PageKrafterDemoStrings.SavedPage] = "Trang đã lưu",
        [PageKrafterDemoStrings.SavedEmail] = "Email đã lưu",
        [PageKrafterDemoStrings.PreviewLead] = "Đây là HTML đã xuất, được hiển thị theo cách một trang web sẽ hiển thị.",
        [PageKrafterDemoStrings.PreviewZones] = "Mã vùng nội dung đã được thay bằng nội dung của vùng, như trang web chủ làm khi hiển thị trang.",
        [PageKrafterDemoStrings.NothingSaved] = "Chưa có gì được lưu. Mở trình tạo và nhấn Lưu.",
        [PageKrafterDemoStrings.GivenName] = "Tên",
        [PageKrafterDemoStrings.FamilyName] = "Họ",
        [PageKrafterDemoStrings.DateOfBirth] = "Ngày sinh",
    };
}