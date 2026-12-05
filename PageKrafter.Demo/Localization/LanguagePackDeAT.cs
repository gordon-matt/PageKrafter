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
        [PageKrafterDemoStrings.PageBuilder] = "Seiteneditor",
        [PageKrafterDemoStrings.EmailBuilder] = "E-Mail-Editor",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Seiteneditor · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "E-Mail-Editor · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Vorschau · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Ziehen Sie Bausteine oder Abschnittsvorlagen auf die Seite und klicken Sie dann auf einen Baustein, um ihn zu bearbeiten. Die Gruppe <strong>{0}</strong> zeigt einen vom Host definierten Inhaltsbereich-Baustein, und <strong>{1}</strong> enthält einen als Razor-Komponente geschriebenen Hinweis.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Dieselben Bausteine werden als Tabellen mit Inline-Stilen dargestellt, damit das Ergebnis in E-Mail-Programmen funktioniert. Nur für das Web gedachte Bausteine fehlen in der Palette.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Gespeicherte Seite öffnen",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Gespeicherte E-Mail öffnen",
        [PageKrafterDemoStrings.SavedAt] = "Gespeichert um {0}",
        [PageKrafterDemoStrings.Saved] = "Gespeichert.",
        [PageKrafterDemoStrings.DemoPages] = "Demoseiten",
        [PageKrafterDemoStrings.SavedPage] = "Gespeicherte Seite",
        [PageKrafterDemoStrings.SavedEmail] = "Gespeicherte E-Mail",
        [PageKrafterDemoStrings.PreviewLead] = "Dies ist das exportierte HTML, so angezeigt, wie eine Website es zeigen würde.",
        [PageKrafterDemoStrings.PreviewZones] = "Inhaltsbereich-Tokens wurden durch den Inhalt des Bereichs ersetzt, so wie eine Host-Website die Seite anzeigen würde.",
        [PageKrafterDemoStrings.NothingSaved] = "Es wurde noch nichts gespeichert. Öffnen Sie den Editor und klicken Sie auf Speichern.",
        [PageKrafterDemoStrings.GivenName] = "Vorname",
        [PageKrafterDemoStrings.FamilyName] = "Nachname",
        [PageKrafterDemoStrings.DateOfBirth] = "Geburtsdatum",
    };
}