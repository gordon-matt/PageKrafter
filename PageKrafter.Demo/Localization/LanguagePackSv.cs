namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for sv.</summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "Demobiblioteket har inga videofiler.",
        [PageKrafterDemoStrings.NoImageFiles] = "Demobiblioteket har inga bildfiler.",
        [PageKrafterDemoStrings.NoFiles] = "Demobiblioteket har inga filer.",
        [PageKrafterDemoStrings.ChooseFile] = "Välj en fil",
        [PageKrafterDemoStrings.ContentZone] = "Innehållszon",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Visar innehållsblocken som är kopplade till en CMS-zon.",
        [PageKrafterDemoStrings.Zone] = "Zon",
        [PageKrafterDemoStrings.ZoneHelp] = "Lägg till och ordna zonens innehållsblock i CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Välj en zon…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Välj en zon för det här blocket i inställningarna.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zon: {0}",
        [PageKrafterDemoStrings.Callout] = "Markering",
        [PageKrafterDemoStrings.CalloutDescription] = "En framhävd notis som kan innehålla vilka block som helst.",
        [PageKrafterDemoStrings.CalloutSlot] = "den här markeringen",
        [PageKrafterDemoStrings.Title] = "Rubrik",
        [PageKrafterDemoStrings.Tone] = "Ton",
        [PageKrafterDemoStrings.GoodToKnow] = "Bra att veta",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Lägg vilka block som helst här. Dra in fler från paletten.</p>",
        [PageKrafterDemoStrings.Info] = "Info",
        [PageKrafterDemoStrings.Success] = "Klart",
        [PageKrafterDemoStrings.Warning] = "Varning",
        [PageKrafterDemoStrings.Danger] = "Fara",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}