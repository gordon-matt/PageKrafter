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
        [PageKrafterDemoStrings.PageBuilder] = "Sidbyggare",
        [PageKrafterDemoStrings.EmailBuilder] = "E-postbyggare",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Sidbyggare · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "E-postbyggare · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Förhandsgranska · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Dra block eller avsnittsmallar till sidan och klicka sedan på ett block för att redigera det. Gruppen <strong>{0}</strong> visar ett värddefinierat innehållszonblock, och <strong>{1}</strong> innehåller en markering skriven som en Razor-komponent.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Samma block ritas som tabeller med infogade format, så resultatet fungerar i e-postklienter. Block som bara är för webben finns inte i paletten.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Öppna den sparade sidan",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Öppna det sparade e-postmeddelandet",
        [PageKrafterDemoStrings.SavedAt] = "Sparat kl. {0}",
        [PageKrafterDemoStrings.Saved] = "Sparat.",
        [PageKrafterDemoStrings.DemoPages] = "Demosidor",
        [PageKrafterDemoStrings.SavedPage] = "Sparad sida",
        [PageKrafterDemoStrings.SavedEmail] = "Sparad e-post",
        [PageKrafterDemoStrings.PreviewLead] = "Det här är den exporterade HTML-koden, visad som en webbplats skulle visa den.",
        [PageKrafterDemoStrings.PreviewZones] = "Innehållszonens token har bytts ut mot zonens innehåll, så som en värdwebbplats gör när sidan visas.",
        [PageKrafterDemoStrings.NothingSaved] = "Inget har sparats ännu. Öppna byggaren och tryck på Spara.",
        [PageKrafterDemoStrings.GivenName] = "Förnamn",
        [PageKrafterDemoStrings.FamilyName] = "Efternamn",
        [PageKrafterDemoStrings.DateOfBirth] = "Födelsedatum",
    };
}