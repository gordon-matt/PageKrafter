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
        [PageKrafterDemoStrings.PageBuilder] = "页面构建器",
        [PageKrafterDemoStrings.EmailBuilder] = "邮件构建器",
        [PageKrafterDemoStrings.PageBuilderTitle] = "页面构建器 · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "邮件构建器 · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "预览 · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "将区块或分区模板拖到页面上，然后单击区块进行编辑。<strong>{0}</strong> 组显示宿主定义的内容区域区块，<strong>{1}</strong> 中是写成 Razor 组件的标注。",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "同样的区块会渲染为带内联样式的表格，因此结果可以在邮件客户端中使用。仅用于网页的区块不会出现在面板中。",
        [PageKrafterDemoStrings.OpenSavedPage] = "打开已保存的页面",
        [PageKrafterDemoStrings.OpenSavedEmail] = "打开已保存的邮件",
        [PageKrafterDemoStrings.SavedAt] = "已于 {0} 保存",
        [PageKrafterDemoStrings.Saved] = "已保存。",
        [PageKrafterDemoStrings.DemoPages] = "演示页面",
        [PageKrafterDemoStrings.SavedPage] = "已保存的页面",
        [PageKrafterDemoStrings.SavedEmail] = "已保存的邮件",
        [PageKrafterDemoStrings.PreviewLead] = "这是导出的 HTML，按网站展示它的方式显示。",
        [PageKrafterDemoStrings.PreviewZones] = "内容区域标记已替换为该区域的内容，就像宿主网站显示页面时那样。",
        [PageKrafterDemoStrings.NothingSaved] = "尚未保存任何内容。打开构建器并按保存。",
        [PageKrafterDemoStrings.GivenName] = "名",
        [PageKrafterDemoStrings.FamilyName] = "姓",
        [PageKrafterDemoStrings.DateOfBirth] = "出生日期",
    };
}