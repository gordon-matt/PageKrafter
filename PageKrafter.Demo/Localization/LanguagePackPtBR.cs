namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for pt-BR.</summary>
[LocalizePack]
public sealed class LanguagePackPtBR : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "pt-BR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "A biblioteca de demonstração não tem arquivos de vídeo.",
        [PageKrafterDemoStrings.NoImageFiles] = "A biblioteca de demonstração não tem arquivos de imagem.",
        [PageKrafterDemoStrings.NoFiles] = "A biblioteca de demonstração não tem arquivos.",
        [PageKrafterDemoStrings.ChooseFile] = "Escolher um arquivo",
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
        [PageKrafterDemoStrings.PageBuilder] = "Editor de páginas",
        [PageKrafterDemoStrings.EmailBuilder] = "Editor de e-mail",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Editor de páginas · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Editor de e-mail · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Pré-visualização · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Arraste blocos ou modelos de seção para a página e clique em um bloco para editá-lo. O grupo <strong>{0}</strong> mostra um bloco de zona de conteúdo definido pelo host, e <strong>{1}</strong> contém um destaque escrito como componente Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Os mesmos blocos são renderizados como tabelas com estilos inline, para o resultado funcionar nos clientes de e-mail. Os blocos exclusivos da web ficam de fora da paleta.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Abrir a página salva",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Abrir o e-mail salvo",
        [PageKrafterDemoStrings.SavedAt] = "Salvo às {0}",
        [PageKrafterDemoStrings.Saved] = "Salvo.",
        [PageKrafterDemoStrings.DemoPages] = "Páginas de demonstração",
        [PageKrafterDemoStrings.SavedPage] = "Página salva",
        [PageKrafterDemoStrings.SavedEmail] = "E-mail salvo",
        [PageKrafterDemoStrings.PreviewLead] = "Este é o HTML exportado, mostrado como um site o mostraria.",
        [PageKrafterDemoStrings.PreviewZones] = "Os tokens de zona de conteúdo foram trocados pelo conteúdo da zona, como um site host faria ao mostrar a página.",
        [PageKrafterDemoStrings.NothingSaved] = "Nada foi salvo ainda. Abra o editor e pressione Salvar.",
        [PageKrafterDemoStrings.GivenName] = "Nome",
        [PageKrafterDemoStrings.FamilyName] = "Sobrenome",
        [PageKrafterDemoStrings.DateOfBirth] = "Data de nascimento",
    };
}