namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for id.</summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "Pustaka demo tidak memiliki file video.",
        [PageKrafterDemoStrings.NoImageFiles] = "Pustaka demo tidak memiliki file gambar.",
        [PageKrafterDemoStrings.NoFiles] = "Pustaka demo tidak memiliki file.",
        [PageKrafterDemoStrings.ChooseFile] = "Pilih file",
        [PageKrafterDemoStrings.ContentZone] = "Zona konten",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Menampilkan blok konten yang ditetapkan ke zona CMS.",
        [PageKrafterDemoStrings.Zone] = "Zona",
        [PageKrafterDemoStrings.ZoneHelp] = "Tambahkan dan urutkan blok konten zona di CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Pilih zona…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Pilih zona untuk blok ini di pengaturan.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zona: {0}",
        [PageKrafterDemoStrings.Callout] = "Catatan",
        [PageKrafterDemoStrings.CalloutDescription] = "Catatan yang disorot dan dapat menampung blok apa pun.",
        [PageKrafterDemoStrings.CalloutSlot] = "catatan ini",
        [PageKrafterDemoStrings.Title] = "Judul",
        [PageKrafterDemoStrings.Tone] = "Nada",
        [PageKrafterDemoStrings.GoodToKnow] = "Baik untuk diketahui",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Letakkan blok apa pun di sini. Seret lagi dari palet.</p>",
        [PageKrafterDemoStrings.Info] = "Info",
        [PageKrafterDemoStrings.Success] = "Berhasil",
        [PageKrafterDemoStrings.Warning] = "Peringatan",
        [PageKrafterDemoStrings.Danger] = "Bahaya",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}