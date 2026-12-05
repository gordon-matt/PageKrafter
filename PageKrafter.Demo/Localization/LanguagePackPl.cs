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
        [PageKrafterDemoStrings.PageBuilder] = "Edytor stron",
        [PageKrafterDemoStrings.EmailBuilder] = "Edytor e-mail",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Edytor stron · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Edytor e-mail · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Podgląd · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Przeciągnij bloki lub szablony sekcji na stronę, a następnie kliknij blok, aby go edytować. Grupa <strong>{0}</strong> pokazuje blok strefy treści zdefiniowany przez hosta, a <strong>{1}</strong> zawiera wyróżnienie napisane jako komponent Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Te same bloki są renderowane jako tabele ze stylami osadzonymi, więc wynik działa w klientach poczty. Bloków przeznaczonych tylko dla sieci nie ma w palecie.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Otwórz zapisaną stronę",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Otwórz zapisany e-mail",
        [PageKrafterDemoStrings.SavedAt] = "Zapisano o {0}",
        [PageKrafterDemoStrings.Saved] = "Zapisano.",
        [PageKrafterDemoStrings.DemoPages] = "Strony demonstracyjne",
        [PageKrafterDemoStrings.SavedPage] = "Zapisana strona",
        [PageKrafterDemoStrings.SavedEmail] = "Zapisany e-mail",
        [PageKrafterDemoStrings.PreviewLead] = "To jest wyeksportowany HTML, pokazany tak, jak pokazałaby go witryna.",
        [PageKrafterDemoStrings.PreviewZones] = "Tokeny strefy treści zostały zastąpione treścią strefy, tak jak zrobiłaby to witryna hosta podczas wyświetlania strony.",
        [PageKrafterDemoStrings.NothingSaved] = "Nic jeszcze nie zapisano. Otwórz edytor i naciśnij Zapisz.",
        [PageKrafterDemoStrings.GivenName] = "Imię",
        [PageKrafterDemoStrings.FamilyName] = "Nazwisko",
        [PageKrafterDemoStrings.DateOfBirth] = "Data urodzenia",
    };
}