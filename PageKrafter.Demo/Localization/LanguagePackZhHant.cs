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
        [PageKrafterDemoStrings.PageBuilder] = "頁面組建器",
        [PageKrafterDemoStrings.EmailBuilder] = "郵件組建器",
        [PageKrafterDemoStrings.PageBuilderTitle] = "頁面組建器 · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "郵件組建器 · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "預覽 · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "將區塊或區段範本拖到頁面上，然後按一下區塊進行編輯。<strong>{0}</strong> 群組顯示主機定義的內容區域區塊，<strong>{1}</strong> 中是寫成 Razor 元件的標注。",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "相同的區塊會呈現為帶內嵌樣式的表格，因此結果可在郵件用戶端中使用。僅供網頁使用的區塊不會出現在面板中。",
        [PageKrafterDemoStrings.OpenSavedPage] = "開啟已儲存的頁面",
        [PageKrafterDemoStrings.OpenSavedEmail] = "開啟已儲存的郵件",
        [PageKrafterDemoStrings.SavedAt] = "已於 {0} 儲存",
        [PageKrafterDemoStrings.Saved] = "已儲存。",
        [PageKrafterDemoStrings.DemoPages] = "演示頁面",
        [PageKrafterDemoStrings.SavedPage] = "已儲存的頁面",
        [PageKrafterDemoStrings.SavedEmail] = "已儲存的郵件",
        [PageKrafterDemoStrings.PreviewLead] = "這是匯出的 HTML，依網站展示它的方式顯示。",
        [PageKrafterDemoStrings.PreviewZones] = "內容區域標記已替換為該區域的內容，就像主機網站顯示頁面時那樣。",
        [PageKrafterDemoStrings.NothingSaved] = "尚未儲存任何內容。開啟組建器並按儲存。",
        [PageKrafterDemoStrings.GivenName] = "名",
        [PageKrafterDemoStrings.FamilyName] = "姓",
        [PageKrafterDemoStrings.DateOfBirth] = "出生日期",
    };
}