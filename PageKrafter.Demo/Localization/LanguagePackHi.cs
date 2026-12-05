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
        [PageKrafterDemoStrings.PageBuilder] = "पृष्ठ बिल्डर",
        [PageKrafterDemoStrings.EmailBuilder] = "ईमेल बिल्डर",
        [PageKrafterDemoStrings.PageBuilderTitle] = "पृष्ठ बिल्डर · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "ईमेल बिल्डर · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "पूर्वावलोकन · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "ब्लॉक या अनुभाग टेम्पलेट को पृष्ठ पर खींचें, फिर संपादित करने के लिए किसी ब्लॉक पर क्लिक करें। <strong>{0}</strong> समूह होस्ट द्वारा परिभाषित सामग्री क्षेत्र ब्लॉक दिखाता है, और <strong>{1}</strong> में Razor घटक के रूप में लिखा कॉलआउट है।",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "वही ब्लॉक इनलाइन शैलियों वाली तालिकाओं के रूप में रेंडर होते हैं, इसलिए परिणाम ईमेल क्लाइंट में काम करता है। केवल वेब वाले ब्लॉक पैलेट में नहीं होते।",
        [PageKrafterDemoStrings.OpenSavedPage] = "सहेजा गया पृष्ठ खोलें",
        [PageKrafterDemoStrings.OpenSavedEmail] = "सहेजा गया ईमेल खोलें",
        [PageKrafterDemoStrings.SavedAt] = "{0} पर सहेजा गया",
        [PageKrafterDemoStrings.Saved] = "सहेजा गया.",
        [PageKrafterDemoStrings.DemoPages] = "डेमो पृष्ठ",
        [PageKrafterDemoStrings.SavedPage] = "सहेजा गया पृष्ठ",
        [PageKrafterDemoStrings.SavedEmail] = "सहेजा गया ईमेल",
        [PageKrafterDemoStrings.PreviewLead] = "यह निर्यात किया गया HTML है, जैसा कोई साइट उसे दिखाती।",
        [PageKrafterDemoStrings.PreviewZones] = "सामग्री क्षेत्र टोकन को क्षेत्र की सामग्री से बदल दिया गया है, जैसा होस्ट साइट पृष्ठ दिखाते समय करती है।",
        [PageKrafterDemoStrings.NothingSaved] = "अभी तक कुछ सहेजा नहीं गया है। बिल्डर खोलें और सहेजें दबाएँ।",
        [PageKrafterDemoStrings.GivenName] = "नाम",
        [PageKrafterDemoStrings.FamilyName] = "उपनाम",
        [PageKrafterDemoStrings.DateOfBirth] = "जन्म तिथि",
    };
}