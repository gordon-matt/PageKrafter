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
        [PageKrafterDemoStrings.PageBuilder] = "Page builder",
        [PageKrafterDemoStrings.EmailBuilder] = "Email builder",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Page builder · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Email builder · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Preview · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Drag blocks or section templates onto the page, then click a block to edit it. The <strong>{0}</strong> group shows a host-defined content zone block, and <strong>{1}</strong> holds a callout written as a Razor component.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "The same blocks render as tables with inline styles, so the result works in email clients. Web-only blocks are left out of the palette.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Open the saved page",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Open the saved email",
        [PageKrafterDemoStrings.SavedAt] = "Saved at {0}",
        [PageKrafterDemoStrings.Saved] = "Saved.",
        [PageKrafterDemoStrings.DemoPages] = "Demo pages",
        [PageKrafterDemoStrings.SavedPage] = "Saved page",
        [PageKrafterDemoStrings.SavedEmail] = "Saved email",
        [PageKrafterDemoStrings.PreviewLead] = "This is the exported HTML, shown the way a site would show it.",
        [PageKrafterDemoStrings.PreviewZones] = "Content zone tokens have been swapped for the zone's content, as a host site would do when showing the page.",
        [PageKrafterDemoStrings.NothingSaved] = "Nothing has been saved yet. Open the builder and press Save.",
        [PageKrafterDemoStrings.GivenName] = "Given name",
        [PageKrafterDemoStrings.FamilyName] = "Family name",
        [PageKrafterDemoStrings.DateOfBirth] = "Date of birth",
    };
}