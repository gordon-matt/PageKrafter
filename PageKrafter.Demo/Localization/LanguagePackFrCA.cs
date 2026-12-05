namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for fr-CA.</summary>
[LocalizePack]
public sealed class LanguagePackFrCA : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "fr-CA";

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
        [PageKrafterDemoStrings.PageBuilder] = "Éditeur de page",
        [PageKrafterDemoStrings.EmailBuilder] = "Éditeur de courriel",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Éditeur de page · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Éditeur de courriel · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Aperçu · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Glissez des blocs ou des modèles de section sur la page, puis cliquez sur un bloc pour le modifier. Le groupe <strong>{0}</strong> présente un bloc de zone de contenu défini par l'hôte, et <strong>{1}</strong> contient un encadré écrit comme un composant Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Les mêmes blocs s'affichent sous forme de tableaux avec des styles en ligne, afin que le résultat fonctionne dans les clients de courriel. Les blocs réservés au web sont absents de la palette.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Ouvrir la page enregistrée",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Ouvrir le courriel enregistré",
        [PageKrafterDemoStrings.SavedAt] = "Enregistré à {0}",
        [PageKrafterDemoStrings.Saved] = "Enregistré.",
        [PageKrafterDemoStrings.DemoPages] = "Pages de démonstration",
        [PageKrafterDemoStrings.SavedPage] = "Page enregistrée",
        [PageKrafterDemoStrings.SavedEmail] = "Courriel enregistré",
        [PageKrafterDemoStrings.PreviewLead] = "Voici le HTML exporté, affiché comme le ferait un site.",
        [PageKrafterDemoStrings.PreviewZones] = "Les jetons de zone de contenu ont été remplacés par le contenu de la zone, comme le ferait un site hôte en affichant la page.",
        [PageKrafterDemoStrings.NothingSaved] = "Rien n'a encore été enregistré. Ouvrez l'éditeur et cliquez sur Enregistrer.",
        [PageKrafterDemoStrings.GivenName] = "Prénom",
        [PageKrafterDemoStrings.FamilyName] = "Nom de famille",
        [PageKrafterDemoStrings.DateOfBirth] = "Date de naissance",
    };
}