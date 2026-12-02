namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for pl.</summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "Biblioteka demonstracyjna nie ma plików wideo.",
        [PageKrafterDemoStrings.NoImageFiles] = "Biblioteka demonstracyjna nie ma plików obrazów.",
        [PageKrafterDemoStrings.NoFiles] = "Biblioteka demonstracyjna nie ma plików.",
        [PageKrafterDemoStrings.ChooseFile] = "Wybierz plik",
        [PageKrafterDemoStrings.ContentZone] = "Strefa treści",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Pokazuje bloki treści przypisane do strefy CMS.",
        [PageKrafterDemoStrings.Zone] = "Strefa",
        [PageKrafterDemoStrings.ZoneHelp] = "Dodaj i uporządkuj bloki treści strefy w CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Wybierz strefę…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Wybierz strefę dla tego bloku w ustawieniach.",
        [PageKrafterDemoStrings.ZoneBadge] = "Strefa: {0}",
        [PageKrafterDemoStrings.Callout] = "Wyróżnienie",
        [PageKrafterDemoStrings.CalloutDescription] = "Wyróżniona notatka, która może zawierać dowolne bloki.",
        [PageKrafterDemoStrings.CalloutSlot] = "to wyróżnienie",
        [PageKrafterDemoStrings.Title] = "Tytuł",
        [PageKrafterDemoStrings.Tone] = "Ton",
        [PageKrafterDemoStrings.GoodToKnow] = "Warto wiedzieć",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Umieść tu dowolne bloki. Przeciągnij kolejne z palety.</p>",
        [PageKrafterDemoStrings.Info] = "Informacja",
        [PageKrafterDemoStrings.Success] = "Sukces",
        [PageKrafterDemoStrings.Warning] = "Ostrzeżenie",
        [PageKrafterDemoStrings.Danger] = "Niebezpieczeństwo",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}