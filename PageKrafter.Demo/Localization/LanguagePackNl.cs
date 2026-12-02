namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for nl.</summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "De demobibliotheek heeft geen videobestanden.",
        [PageKrafterDemoStrings.NoImageFiles] = "De demobibliotheek heeft geen afbeeldingsbestanden.",
        [PageKrafterDemoStrings.NoFiles] = "De demobibliotheek heeft geen bestanden.",
        [PageKrafterDemoStrings.ChooseFile] = "Bestand kiezen",
        [PageKrafterDemoStrings.ContentZone] = "Inhoudszone",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Toont de inhoudsblokken die aan een CMS-zone zijn toegewezen.",
        [PageKrafterDemoStrings.Zone] = "Zone",
        [PageKrafterDemoStrings.ZoneHelp] = "Voeg de inhoudsblokken van de zone toe in het CMS en zet ze in volgorde.",
        [PageKrafterDemoStrings.ChooseZone] = "Kies een zone…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Kies in de instellingen een zone voor dit blok.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zone: {0}",
        [PageKrafterDemoStrings.Callout] = "Oproep",
        [PageKrafterDemoStrings.CalloutDescription] = "Een gemarkeerde notitie die alle blokken kan bevatten.",
        [PageKrafterDemoStrings.CalloutSlot] = "deze oproep",
        [PageKrafterDemoStrings.Title] = "Titel",
        [PageKrafterDemoStrings.Tone] = "Toon",
        [PageKrafterDemoStrings.GoodToKnow] = "Goed om te weten",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Zet hier alle blokken. Sleep er meer vanuit het palet.</p>",
        [PageKrafterDemoStrings.Info] = "Info",
        [PageKrafterDemoStrings.Success] = "Geslaagd",
        [PageKrafterDemoStrings.Warning] = "Waarschuwing",
        [PageKrafterDemoStrings.Danger] = "Gevaar",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}