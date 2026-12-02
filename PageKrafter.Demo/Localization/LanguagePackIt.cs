namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for it.</summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "La raccolta demo non ha file video.",
        [PageKrafterDemoStrings.NoImageFiles] = "La raccolta demo non ha file immagine.",
        [PageKrafterDemoStrings.NoFiles] = "La raccolta demo non ha file.",
        [PageKrafterDemoStrings.ChooseFile] = "Scegli un file",
        [PageKrafterDemoStrings.ContentZone] = "Zona di contenuto",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Mostra i blocchi di contenuto assegnati a una zona del CMS.",
        [PageKrafterDemoStrings.Zone] = "Zona",
        [PageKrafterDemoStrings.ZoneHelp] = "Aggiungi e ordina i blocchi di contenuto della zona nel CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Scegli una zona…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Scegli una zona per questo blocco nelle impostazioni.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zona: {0}",
        [PageKrafterDemoStrings.Callout] = "Riquadro",
        [PageKrafterDemoStrings.CalloutDescription] = "Una nota evidenziata che può contenere qualsiasi blocco.",
        [PageKrafterDemoStrings.CalloutSlot] = "questo riquadro",
        [PageKrafterDemoStrings.Title] = "Titolo",
        [PageKrafterDemoStrings.Tone] = "Tono",
        [PageKrafterDemoStrings.GoodToKnow] = "Buono a sapersi",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Metti qui qualsiasi blocco. Trascina gli altri dalla tavolozza.</p>",
        [PageKrafterDemoStrings.Info] = "Informazione",
        [PageKrafterDemoStrings.Success] = "Successo",
        [PageKrafterDemoStrings.Warning] = "Avviso",
        [PageKrafterDemoStrings.Danger] = "Pericolo",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}