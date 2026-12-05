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
        [PageKrafterDemoStrings.PageBuilder] = "Editor di pagine",
        [PageKrafterDemoStrings.EmailBuilder] = "Editor di email",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Editor di pagine · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Editor di email · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Anteprima · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Trascina blocchi o modelli di sezione sulla pagina, poi fai clic su un blocco per modificarlo. Il gruppo <strong>{0}</strong> mostra un blocco di zona di contenuto definito dall'host, e <strong>{1}</strong> contiene un riquadro scritto come componente Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Gli stessi blocchi vengono resi come tabelle con stili in linea, così il risultato funziona nei client di posta. I blocchi solo per il web non compaiono nella tavolozza.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Apri la pagina salvata",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Apri l'email salvata",
        [PageKrafterDemoStrings.SavedAt] = "Salvato alle {0}",
        [PageKrafterDemoStrings.Saved] = "Salvato.",
        [PageKrafterDemoStrings.DemoPages] = "Pagine demo",
        [PageKrafterDemoStrings.SavedPage] = "Pagina salvata",
        [PageKrafterDemoStrings.SavedEmail] = "Email salvata",
        [PageKrafterDemoStrings.PreviewLead] = "Questo è l'HTML esportato, mostrato come lo mostrerebbe un sito.",
        [PageKrafterDemoStrings.PreviewZones] = "I token della zona di contenuto sono stati sostituiti con il contenuto della zona, come farebbe un sito host nel mostrare la pagina.",
        [PageKrafterDemoStrings.NothingSaved] = "Non è stato ancora salvato nulla. Apri l'editor e premi Salva.",
        [PageKrafterDemoStrings.GivenName] = "Nome",
        [PageKrafterDemoStrings.FamilyName] = "Cognome",
        [PageKrafterDemoStrings.DateOfBirth] = "Data di nascita",
    };
}