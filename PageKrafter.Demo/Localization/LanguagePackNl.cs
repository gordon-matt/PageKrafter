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
        [PageKrafterDemoStrings.PageBuilder] = "Paginabouwer",
        [PageKrafterDemoStrings.EmailBuilder] = "E-mailbouwer",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Paginabouwer · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "E-mailbouwer · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Voorbeeld · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Sleep blokken of sectiesjablonen naar de pagina en klik daarna op een blok om het te bewerken. De groep <strong>{0}</strong> toont een door de host gedefinieerd inhoudszoneblok, en <strong>{1}</strong> bevat een oproep die als Razor-component is geschreven.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Dezelfde blokken worden weergegeven als tabellen met inline stijlen, zodat het resultaat werkt in e-mailprogramma's. Blokken die alleen voor het web zijn, staan niet in het palet.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Opgeslagen pagina openen",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Opgeslagen e-mail openen",
        [PageKrafterDemoStrings.SavedAt] = "Opgeslagen om {0}",
        [PageKrafterDemoStrings.Saved] = "Opgeslagen.",
        [PageKrafterDemoStrings.DemoPages] = "Demopagina's",
        [PageKrafterDemoStrings.SavedPage] = "Opgeslagen pagina",
        [PageKrafterDemoStrings.SavedEmail] = "Opgeslagen e-mail",
        [PageKrafterDemoStrings.PreviewLead] = "Dit is de geëxporteerde HTML, getoond zoals een site die zou tonen.",
        [PageKrafterDemoStrings.PreviewZones] = "Tokens van de inhoudszone zijn vervangen door de inhoud van de zone, zoals een hostsite doet bij het tonen van de pagina.",
        [PageKrafterDemoStrings.NothingSaved] = "Er is nog niets opgeslagen. Open de bouwer en klik op Opslaan.",
        [PageKrafterDemoStrings.GivenName] = "Voornaam",
        [PageKrafterDemoStrings.FamilyName] = "Achternaam",
        [PageKrafterDemoStrings.DateOfBirth] = "Geboortedatum",
    };
}