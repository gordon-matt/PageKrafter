using Heroicsoft.NetForge.Components.Toasts;
using PageKrafter.Demo.Storage;
using PageKrafter.Editing;

namespace PageKrafter.Demo.Components.Pages;

public partial class BuilderPage
{
    private string? json;
    private bool loaded;
    private string? status;

    [Inject]
    private DemoPageStore Pages { get; set; } = default!;

    [Inject]
    private ToastService Toasts { get; set; } = default!;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    [Parameter, EditorRequired]
    public string Name { get; set; } = default!;

    [Parameter]
    public DocumentMode Mode { get; set; } = DocumentMode.Web;

    [Parameter]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Placeholders offered in email mode. The demo supplies a sample list; a host supplies its own.</summary>
    [Parameter]
    public IReadOnlyList<EditorToken>? Tokens { get; set; }

    protected override async Task OnInitializedAsync()
    {
        json = await Pages.LoadAsync(Name);
        loaded = true;
    }

    private async Task SaveAsync(PageDocument document)
    {
        await Pages.SaveAsync(Name, document);
        status = Localizer[PageKrafterDemoStrings.SavedAt, DateTime.Now.ToString("HH:mm:ss")];
        Toasts.Success(Localizer[PageKrafterDemoStrings.Saved]);
    }

    private string OpenSavedText => Localizer[Mode == DocumentMode.Email ? PageKrafterDemoStrings.OpenSavedEmail : PageKrafterDemoStrings.OpenSavedPage];
}
