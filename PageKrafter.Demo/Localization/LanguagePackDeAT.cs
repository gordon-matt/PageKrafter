namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for de-AT.</summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "Die Demo-Bibliothek hat keine Videodateien.",
        [PageKrafterDemoStrings.NoImageFiles] = "Die Demo-Bibliothek hat keine Bilddateien.",
        [PageKrafterDemoStrings.NoFiles] = "Die Demo-Bibliothek hat keine Dateien.",
        [PageKrafterDemoStrings.ChooseFile] = "Datei auswählen",
        [PageKrafterDemoStrings.ContentZone] = "Inhaltsbereich",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Zeigt die Inhaltsblöcke, die einem CMS-Bereich zugeordnet sind.",
        [PageKrafterDemoStrings.Zone] = "Bereich",
        [PageKrafterDemoStrings.ZoneHelp] = "Fügen Sie die Inhaltsblöcke des Bereichs im CMS hinzu und ordnen Sie sie.",
        [PageKrafterDemoStrings.ChooseZone] = "Bereich auswählen…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Wählen Sie in den Einstellungen einen Bereich für diesen Block.",
        [PageKrafterDemoStrings.ZoneBadge] = "Bereich: {0}",
        [PageKrafterDemoStrings.Callout] = "Hinweis",
        [PageKrafterDemoStrings.CalloutDescription] = "Eine hervorgehobene Notiz, die beliebige Bausteine aufnehmen kann.",
        [PageKrafterDemoStrings.CalloutSlot] = "diesen Hinweis",
        [PageKrafterDemoStrings.Title] = "Titel",
        [PageKrafterDemoStrings.Tone] = "Ton",
        [PageKrafterDemoStrings.GoodToKnow] = "Gut zu wissen",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Legen Sie hier beliebige Bausteine ab. Ziehen Sie weitere aus der Palette hinein.</p>",
        [PageKrafterDemoStrings.Info] = "Info",
        [PageKrafterDemoStrings.Success] = "Erfolg",
        [PageKrafterDemoStrings.Warning] = "Warnung",
        [PageKrafterDemoStrings.Danger] = "Gefahr",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}