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
        [PageKrafterDemoStrings.PageBuilder] = "منشئ الصفحات",
        [PageKrafterDemoStrings.EmailBuilder] = "منشئ البريد",
        [PageKrafterDemoStrings.PageBuilderTitle] = "منشئ الصفحات · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "منشئ البريد · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "معاينة · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "اسحب الكتل أو قوالب الأقسام إلى الصفحة، ثم انقر كتلة لتحريرها. تعرض مجموعة <strong>{0}</strong> كتلة منطقة محتوى يعرّفها المضيف، وتضم مجموعة <strong>{1}</strong> ملاحظة مكتوبة كمكون Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "تُعرض الكتل نفسها كجداول بأنماط مضمّنة، فيعمل الناتج في برامج البريد. تُستبعد الكتل الخاصة بالويب من اللوحة.",
        [PageKrafterDemoStrings.OpenSavedPage] = "فتح الصفحة المحفوظة",
        [PageKrafterDemoStrings.OpenSavedEmail] = "فتح البريد المحفوظ",
        [PageKrafterDemoStrings.SavedAt] = "حُفظ في {0}",
        [PageKrafterDemoStrings.Saved] = "تم الحفظ.",
        [PageKrafterDemoStrings.DemoPages] = "صفحات العرض",
        [PageKrafterDemoStrings.SavedPage] = "الصفحة المحفوظة",
        [PageKrafterDemoStrings.SavedEmail] = "البريد المحفوظ",
        [PageKrafterDemoStrings.PreviewLead] = "هذا هو HTML المُصدَّر، معروضاً كما يعرضه الموقع.",
        [PageKrafterDemoStrings.PreviewZones] = "استُبدلت رموز مناطق المحتوى بمحتوى المنطقة، كما يفعل الموقع المضيف عند عرض الصفحة.",
        [PageKrafterDemoStrings.NothingSaved] = "لم يُحفظ شيء بعد. افتح المنشئ واضغط حفظ.",
        [PageKrafterDemoStrings.GivenName] = "الاسم الأول",
        [PageKrafterDemoStrings.FamilyName] = "اسم العائلة",
        [PageKrafterDemoStrings.DateOfBirth] = "تاريخ الميلاد",
    };
}