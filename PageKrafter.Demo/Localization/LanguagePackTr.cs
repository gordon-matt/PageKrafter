namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for tr.</summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "Demo kitaplığında video dosyası yok.",
        [PageKrafterDemoStrings.NoImageFiles] = "Demo kitaplığında görsel dosyası yok.",
        [PageKrafterDemoStrings.NoFiles] = "Demo kitaplığında dosya yok.",
        [PageKrafterDemoStrings.ChooseFile] = "Dosya seç",
        [PageKrafterDemoStrings.ContentZone] = "İçerik alanı",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Bir CMS alanına atanmış içerik bloklarını gösterir.",
        [PageKrafterDemoStrings.Zone] = "Alan",
        [PageKrafterDemoStrings.ZoneHelp] = "Alanın içerik bloklarını CMS'de ekleyin ve sıralayın.",
        [PageKrafterDemoStrings.ChooseZone] = "Bir alan seçin…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Ayarlarda bu blok için bir alan seçin.",
        [PageKrafterDemoStrings.ZoneBadge] = "Alan: {0}",
        [PageKrafterDemoStrings.Callout] = "Vurgu",
        [PageKrafterDemoStrings.CalloutDescription] = "İstediğiniz blokları tutabilen vurgulu bir not.",
        [PageKrafterDemoStrings.CalloutSlot] = "bu vurguyu",
        [PageKrafterDemoStrings.Title] = "Başlık",
        [PageKrafterDemoStrings.Tone] = "Ton",
        [PageKrafterDemoStrings.GoodToKnow] = "Bilmekte fayda var",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Buraya istediğiniz blokları koyun. Paletten daha fazlasını sürükleyin.</p>",
        [PageKrafterDemoStrings.Info] = "Bilgi",
        [PageKrafterDemoStrings.Success] = "Başarılı",
        [PageKrafterDemoStrings.Warning] = "Uyarı",
        [PageKrafterDemoStrings.Danger] = "Tehlike",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}