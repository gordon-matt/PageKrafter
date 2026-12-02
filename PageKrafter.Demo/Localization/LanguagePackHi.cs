namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for hi.</summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "डेमो लाइब्रेरी में कोई वीडियो फ़ाइल नहीं है.",
        [PageKrafterDemoStrings.NoImageFiles] = "डेमो लाइब्रेरी में कोई छवि फ़ाइल नहीं है.",
        [PageKrafterDemoStrings.NoFiles] = "डेमो लाइब्रेरी में कोई फ़ाइल नहीं है.",
        [PageKrafterDemoStrings.ChooseFile] = "फ़ाइल चुनें",
        [PageKrafterDemoStrings.ContentZone] = "सामग्री क्षेत्र",
        [PageKrafterDemoStrings.ContentZoneDescription] = "CMS क्षेत्र को दिए गए सामग्री ब्लॉक दिखाता है.",
        [PageKrafterDemoStrings.Zone] = "क्षेत्र",
        [PageKrafterDemoStrings.ZoneHelp] = "CMS में क्षेत्र के सामग्री ब्लॉक जोड़ें और क्रम दें.",
        [PageKrafterDemoStrings.ChooseZone] = "क्षेत्र चुनें…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "सेटिंग में इस ब्लॉक के लिए एक क्षेत्र चुनें.",
        [PageKrafterDemoStrings.ZoneBadge] = "क्षेत्र: {0}",
        [PageKrafterDemoStrings.Callout] = "नोट",
        [PageKrafterDemoStrings.CalloutDescription] = "एक उभरा हुआ नोट, जिसमें कोई भी ब्लॉक आ सकता है.",
        [PageKrafterDemoStrings.CalloutSlot] = "यह नोट",
        [PageKrafterDemoStrings.Title] = "शीर्षक",
        [PageKrafterDemoStrings.Tone] = "स्वर",
        [PageKrafterDemoStrings.GoodToKnow] = "जानना अच्छा है",
        [PageKrafterDemoStrings.CalloutBody] = "<p>यहाँ कोई भी ब्लॉक रखें. पैलेट से और खींचकर लाएँ.</p>",
        [PageKrafterDemoStrings.Info] = "जानकारी",
        [PageKrafterDemoStrings.Success] = "सफल",
        [PageKrafterDemoStrings.Warning] = "चेतावनी",
        [PageKrafterDemoStrings.Danger] = "खतरा",
        [PageKrafterDemoStrings.CategoryDemo] = "डेमो",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}