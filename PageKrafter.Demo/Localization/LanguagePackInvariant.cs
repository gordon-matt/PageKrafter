namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for the invariant culture.</summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "The demo library has no video files.",
        [PageKrafterDemoStrings.NoImageFiles] = "The demo library has no image files.",
        [PageKrafterDemoStrings.NoFiles] = "The demo library has no files.",
        [PageKrafterDemoStrings.ChooseFile] = "Choose a file",
        [PageKrafterDemoStrings.ContentZone] = "Content zone",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Shows the content blocks assigned to a CMS zone.",
        [PageKrafterDemoStrings.Zone] = "Zone",
        [PageKrafterDemoStrings.ZoneHelp] = "Add and order the zone's content blocks in the CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Choose a zone…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Choose a zone for this block in the settings.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zone: {0}",
        [PageKrafterDemoStrings.Callout] = "Callout",
        [PageKrafterDemoStrings.CalloutDescription] = "A highlighted note that can hold any blocks.",
        [PageKrafterDemoStrings.CalloutSlot] = "the callout",
        [PageKrafterDemoStrings.Title] = "Title",
        [PageKrafterDemoStrings.Tone] = "Tone",
        [PageKrafterDemoStrings.GoodToKnow] = "Good to know",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Put any blocks in here. Drag more in from the palette.</p>",
        [PageKrafterDemoStrings.Info] = "Info",
        [PageKrafterDemoStrings.Success] = "Success",
        [PageKrafterDemoStrings.Warning] = "Warning",
        [PageKrafterDemoStrings.Danger] = "Danger",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}