namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for zh-Hans.</summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "演示库中没有视频文件。",
        [PageKrafterDemoStrings.NoImageFiles] = "演示库中没有图像文件。",
        [PageKrafterDemoStrings.NoFiles] = "演示库中没有文件。",
        [PageKrafterDemoStrings.ChooseFile] = "选择文件",
        [PageKrafterDemoStrings.ContentZone] = "内容区域",
        [PageKrafterDemoStrings.ContentZoneDescription] = "显示分配给 CMS 区域的内容区块。",
        [PageKrafterDemoStrings.Zone] = "区域",
        [PageKrafterDemoStrings.ZoneHelp] = "在 CMS 中添加内容区域的区块并排列顺序。",
        [PageKrafterDemoStrings.ChooseZone] = "选择区域…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "在设置中为此区块选择一个区域。",
        [PageKrafterDemoStrings.ZoneBadge] = "区域：{0}",
        [PageKrafterDemoStrings.Callout] = "标注",
        [PageKrafterDemoStrings.CalloutDescription] = "可以放入任意区块的突出说明。",
        [PageKrafterDemoStrings.CalloutSlot] = "此标注",
        [PageKrafterDemoStrings.Title] = "标题",
        [PageKrafterDemoStrings.Tone] = "语气",
        [PageKrafterDemoStrings.GoodToKnow] = "值得了解",
        [PageKrafterDemoStrings.CalloutBody] = "<p>在这里放入任意区块。从面板中再拖入一些。</p>",
        [PageKrafterDemoStrings.Info] = "信息",
        [PageKrafterDemoStrings.Success] = "成功",
        [PageKrafterDemoStrings.Warning] = "警告",
        [PageKrafterDemoStrings.Danger] = "危险",
        [PageKrafterDemoStrings.CategoryDemo] = "演示",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}