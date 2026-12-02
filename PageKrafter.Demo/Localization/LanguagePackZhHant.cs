namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for zh-Hant.</summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "演示庫中沒有影片檔案。",
        [PageKrafterDemoStrings.NoImageFiles] = "演示庫中沒有圖像檔案。",
        [PageKrafterDemoStrings.NoFiles] = "演示庫中沒有檔案。",
        [PageKrafterDemoStrings.ChooseFile] = "選擇檔案",
        [PageKrafterDemoStrings.ContentZone] = "內容區域",
        [PageKrafterDemoStrings.ContentZoneDescription] = "顯示分配給 CMS 區域的內容區塊。",
        [PageKrafterDemoStrings.Zone] = "區域",
        [PageKrafterDemoStrings.ZoneHelp] = "在 CMS 中添加內容區域的區塊並排列順序。",
        [PageKrafterDemoStrings.ChooseZone] = "選擇區域…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "在設定中為此區塊選擇一個區域。",
        [PageKrafterDemoStrings.ZoneBadge] = "區域：{0}",
        [PageKrafterDemoStrings.Callout] = "標注",
        [PageKrafterDemoStrings.CalloutDescription] = "可以放入任意區塊的突出說明。",
        [PageKrafterDemoStrings.CalloutSlot] = "此標注",
        [PageKrafterDemoStrings.Title] = "標題",
        [PageKrafterDemoStrings.Tone] = "語氣",
        [PageKrafterDemoStrings.GoodToKnow] = "值得了解",
        [PageKrafterDemoStrings.CalloutBody] = "<p>在這裡放入任意區塊。從面板中再拖入一些。</p>",
        [PageKrafterDemoStrings.Info] = "資訊",
        [PageKrafterDemoStrings.Success] = "成功",
        [PageKrafterDemoStrings.Warning] = "警告",
        [PageKrafterDemoStrings.Danger] = "危險",
        [PageKrafterDemoStrings.CategoryDemo] = "演示",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}