namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for fr-FR.</summary>
[LocalizePack]
public sealed class LanguagePackFrFR : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "fr-FR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "La bibliothèque de démonstration n'a pas de fichiers vidéo.",
        [PageKrafterDemoStrings.NoImageFiles] = "La bibliothèque de démonstration n'a pas de fichiers image.",
        [PageKrafterDemoStrings.NoFiles] = "La bibliothèque de démonstration n'a pas de fichiers.",
        [PageKrafterDemoStrings.ChooseFile] = "Choisir un fichier",
        [PageKrafterDemoStrings.ContentZone] = "Zone de contenu",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Affiche les blocs de contenu affectés à une zone du CMS.",
        [PageKrafterDemoStrings.Zone] = "Zone",
        [PageKrafterDemoStrings.ZoneHelp] = "Ajoutez et ordonnez les blocs de contenu de la zone dans le CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Choisissez une zone…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Choisissez une zone pour ce bloc dans les paramètres.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zone : {0}",
        [PageKrafterDemoStrings.Callout] = "Encadré",
        [PageKrafterDemoStrings.CalloutDescription] = "Une note mise en évidence qui peut contenir n'importe quels blocs.",
        [PageKrafterDemoStrings.CalloutSlot] = "cet encadré",
        [PageKrafterDemoStrings.Title] = "Titre",
        [PageKrafterDemoStrings.Tone] = "Ton",
        [PageKrafterDemoStrings.GoodToKnow] = "Bon à savoir",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Placez ici n'importe quels blocs. Faites-en glisser d'autres depuis la palette.</p>",
        [PageKrafterDemoStrings.Info] = "Information",
        [PageKrafterDemoStrings.Success] = "Succès",
        [PageKrafterDemoStrings.Warning] = "Avertissement",
        [PageKrafterDemoStrings.Danger] = "Danger",
        [PageKrafterDemoStrings.CategoryDemo] = "Démo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}