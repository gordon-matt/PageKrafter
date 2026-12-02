namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for ar.</summary>
[LocalizePack]
public sealed class LanguagePackAr : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "ar";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "مكتبة العرض لا تحتوي على ملفات فيديو.",
        [PageKrafterDemoStrings.NoImageFiles] = "مكتبة العرض لا تحتوي على ملفات صور.",
        [PageKrafterDemoStrings.NoFiles] = "مكتبة العرض لا تحتوي على ملفات.",
        [PageKrafterDemoStrings.ChooseFile] = "اختر ملفاً",
        [PageKrafterDemoStrings.ContentZone] = "منطقة محتوى",
        [PageKrafterDemoStrings.ContentZoneDescription] = "تعرض كتل المحتوى المعينة لمنطقة في نظام إدارة المحتوى.",
        [PageKrafterDemoStrings.Zone] = "المنطقة",
        [PageKrafterDemoStrings.ZoneHelp] = "أضف كتل محتوى المنطقة ورتّبها في نظام إدارة المحتوى.",
        [PageKrafterDemoStrings.ChooseZone] = "اختر منطقة…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "اختر منطقة لهذه الكتلة من الإعدادات.",
        [PageKrafterDemoStrings.ZoneBadge] = "المنطقة: {0}",
        [PageKrafterDemoStrings.Callout] = "ملاحظة",
        [PageKrafterDemoStrings.CalloutDescription] = "ملاحظة بارزة يمكنها أن تحتوي على أي كتل.",
        [PageKrafterDemoStrings.CalloutSlot] = "الملاحظة",
        [PageKrafterDemoStrings.Title] = "العنوان",
        [PageKrafterDemoStrings.Tone] = "الأسلوب",
        [PageKrafterDemoStrings.GoodToKnow] = "من المفيد معرفته",
        [PageKrafterDemoStrings.CalloutBody] = "<p>ضع أي كتل هنا. اسحب المزيد من اللوحة.</p>",
        [PageKrafterDemoStrings.Info] = "معلومات",
        [PageKrafterDemoStrings.Success] = "نجاح",
        [PageKrafterDemoStrings.Warning] = "تحذير",
        [PageKrafterDemoStrings.Danger] = "خطر",
        [PageKrafterDemoStrings.CategoryDemo] = "عرض",
        [PageKrafterDemoStrings.CategoryCms] = "إدارة المحتوى",
    };
}