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
        [PageKrafterDemoStrings.PageBuilder] = "Editor de páginas",
        [PageKrafterDemoStrings.EmailBuilder] = "Editor de e-mail",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Editor de páginas · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Editor de e-mail · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Pré-visualização · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Arraste blocos ou modelos de secção para a página e clique num bloco para o editar. O grupo <strong>{0}</strong> mostra um bloco de zona de conteúdo definido pelo anfitrião, e <strong>{1}</strong> contém um destaque escrito como componente Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Os mesmos blocos são apresentados como tabelas com estilos inline, para o resultado funcionar nos clientes de e-mail. Os blocos exclusivos da web ficam de fora da paleta.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Abrir a página guardada",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Abrir o e-mail guardado",
        [PageKrafterDemoStrings.SavedAt] = "Guardado às {0}",
        [PageKrafterDemoStrings.Saved] = "Guardado.",
        [PageKrafterDemoStrings.DemoPages] = "Páginas de demonstração",
        [PageKrafterDemoStrings.SavedPage] = "Página guardada",
        [PageKrafterDemoStrings.SavedEmail] = "E-mail guardado",
        [PageKrafterDemoStrings.PreviewLead] = "Este é o HTML exportado, mostrado como um site o mostraria.",
        [PageKrafterDemoStrings.PreviewZones] = "Os tokens de zona de conteúdo foram substituídos pelo conteúdo da zona, como um site anfitrião faria ao mostrar a página.",
        [PageKrafterDemoStrings.NothingSaved] = "Ainda não foi guardado nada. Abra o editor e prima Guardar.",
        [PageKrafterDemoStrings.GivenName] = "Nome próprio",
        [PageKrafterDemoStrings.FamilyName] = "Apelido",
        [PageKrafterDemoStrings.DateOfBirth] = "Data de nascimento",
    };
}