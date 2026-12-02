namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for pt-PT.</summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "A biblioteca de demonstração não tem ficheiros de vídeo.",
        [PageKrafterDemoStrings.NoImageFiles] = "A biblioteca de demonstração não tem ficheiros de imagem.",
        [PageKrafterDemoStrings.NoFiles] = "A biblioteca de demonstração não tem ficheiros.",
        [PageKrafterDemoStrings.ChooseFile] = "Escolher um ficheiro",
        [PageKrafterDemoStrings.ContentZone] = "Zona de conteúdo",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Mostra os blocos de conteúdo atribuídos a uma zona do CMS.",
        [PageKrafterDemoStrings.Zone] = "Zona",
        [PageKrafterDemoStrings.ZoneHelp] = "Adicione e ordene os blocos de conteúdo da zona no CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Escolha uma zona…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Escolha uma zona para este bloco nas configurações.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zona: {0}",
        [PageKrafterDemoStrings.Callout] = "Destaque",
        [PageKrafterDemoStrings.CalloutDescription] = "Uma nota destacada que pode conter qualquer bloco.",
        [PageKrafterDemoStrings.CalloutSlot] = "este destaque",
        [PageKrafterDemoStrings.Title] = "Título",
        [PageKrafterDemoStrings.Tone] = "Tom",
        [PageKrafterDemoStrings.GoodToKnow] = "Bom saber",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Coloque qualquer bloco aqui. Arraste mais da paleta.</p>",
        [PageKrafterDemoStrings.Info] = "Informação",
        [PageKrafterDemoStrings.Success] = "Sucesso",
        [PageKrafterDemoStrings.Warning] = "Aviso",
        [PageKrafterDemoStrings.Danger] = "Perigo",
        [PageKrafterDemoStrings.CategoryDemo] = "Demonstração",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}