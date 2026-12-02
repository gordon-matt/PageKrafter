using static PageKrafter.Templates.Nodes;

namespace PageKrafter.Templates;

/// <summary>The layouts, content sections, starter pages, and starter emails shipped with PageKrafter. Editors can use them but not change or delete them.</summary>
public sealed class BuiltInTemplateProvider : ITemplateProvider
{
    /// <summary>The category for column and sidebar sections. The value is "Layouts".</summary>
    public const string LayoutCategory = "Layouts";

    /// <summary>The category for hero, feature, and call-to-action sections. The value is "Content".</summary>
    public const string ContentCategory = "Content";

    /// <summary>The category for whole starter pages and emails. The value is "Starter pages".</summary>
    public const string PagesCategory = "Starter pages";

    /// <inheritdoc/>
    public Task<IReadOnlyList<PageTemplate>> GetTemplatesAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Build());

    private static string Sample(string key) => PageKrafterText.Get(key);

    private static IReadOnlyList<PageTemplate> Build() =>
    [
        Section("two-columns", "Two columns", LayoutCategory, Columns(string.Empty, ColumnContent(), ColumnContent())),
        Section("three-columns", "Three columns", LayoutCategory, Columns(string.Empty, ColumnContent(), ColumnContent(), ColumnContent())),
        Section("four-columns", "Four columns", LayoutCategory, Columns(string.Empty, ColumnContent(), ColumnContent(), ColumnContent(), ColumnContent())),
        Section("sidebar-left", "Sidebar left", LayoutCategory, Columns("1:3", ColumnContent(Sample(PageKrafterStrings.Samples.Sidebar)), ColumnContent(Sample(PageKrafterStrings.Samples.MainContent)))),
        Section("sidebar-right", "Sidebar right", LayoutCategory, Columns("3:1", ColumnContent(Sample(PageKrafterStrings.Samples.MainContent)), ColumnContent(Sample(PageKrafterStrings.Samples.Sidebar)))),
        Section("hero", "Hero banner", ContentCategory, Hero()),
        Section("feature-trio", "Three features", ContentCategory, Features()),
        Section("image-text", "Image and text", ContentCategory, ImageAndText()),
        Section("call-to-action", "Call to action", ContentCategory, CallToAction()),

        Page("blank", "Blank page", DocumentMode.Web, Nodes.Page()),
        Page("two-column-page", "Two-column page", DocumentMode.Web, Nodes.Page(
            Nodes.Section(Heading(Sample(PageKrafterStrings.Samples.PageTitle), "h1"), Text(Sample(PageKrafterStrings.Samples.ShortText))),
            Nodes.Section(Columns(string.Empty, ColumnContent(), ColumnContent())))),
        Page("three-column-page", "Three-column page", DocumentMode.Web, Nodes.Page(
            Nodes.Section(Heading(Sample(PageKrafterStrings.Samples.PageTitle), "h1"), Text(Sample(PageKrafterStrings.Samples.ShortText))),
            Nodes.Section(Columns(string.Empty, ColumnContent(), ColumnContent(), ColumnContent())))),
        Page("sidebar-page", "Page with sidebar", DocumentMode.Web, Nodes.Page(
            Nodes.Section(Heading(Sample(PageKrafterStrings.Samples.PageTitle), "h1")),
            Nodes.Section(Columns("3:1", ColumnContent(Sample(PageKrafterStrings.Samples.MainContent)), ColumnContent(Sample(PageKrafterStrings.Samples.Sidebar)))))),
        Page("landing-page", "Landing page", DocumentMode.Web, Nodes.Page(Hero(), Features(), ImageAndText(), CallToAction())),

        EmailSection("email-two-columns", "Two columns", LayoutCategory, EmailRow(Columns(string.Empty, ColumnContent(), ColumnContent()))),
        EmailSection("email-hero", "Hero image", ContentCategory, EmailRow(Image(), Spacer("16px"), Heading(Sample(PageKrafterStrings.Samples.EmailHeadline), "h1"), Text(Sample(PageKrafterStrings.Samples.ShortText)), Button(Sample(PageKrafterStrings.Samples.ReadMore)))),
        EmailSection("email-button", "Button row", ContentCategory, EmailRow(Button(Sample(PageKrafterStrings.Samples.CallToAction)))),
        EmailSection("email-footer", "Footer", ContentCategory, EmailFooter()),

        Page("email-blank", "Blank email", DocumentMode.Email, Nodes.Page()),
        Page("email-newsletter", "Newsletter", DocumentMode.Email, Nodes.Page(
            EmailRow(Heading(Sample(PageKrafterStrings.Samples.YourCompany), "h3").With(CommonStyles.Align, "center")),
            EmailRow(Image(), Spacer("16px"), Heading(Sample(PageKrafterStrings.Samples.MonthNews), "h1"), Text(Sample(PageKrafterStrings.Samples.MonthIntro)), Button(Sample(PageKrafterStrings.Samples.ReadStory))),
            EmailRow(Columns(string.Empty, ColumnContent(Sample(PageKrafterStrings.Samples.FirstStory)), ColumnContent(Sample(PageKrafterStrings.Samples.SecondStory)))),
            EmailFooter())),
    ];

    private static BlockNode[] ColumnContent(string? heading = null) =>
        [Heading(heading ?? Sample(PageKrafterStrings.Samples.ColumnHeading), "h3"), Text(Sample(PageKrafterStrings.Samples.ShortText))];

    private static BlockNode Hero() =>
        Nodes.Section(
                Heading(Sample(PageKrafterStrings.Samples.HeroHeadline), "h1").With(CommonStyles.Color, "#ffffff"),
                Text(Sample(PageKrafterStrings.Samples.HeroSupport)),
                Button(Sample(PageKrafterStrings.Samples.GetStarted)).With("size", "lg"))
            .With(CommonStyles.Padding, "96px 16px")
            .With(CommonStyles.Background, "#0f172a")
            .With(CommonStyles.Color, "#ffffff")
            .With(CommonStyles.Align, "center")
            .With("maxWidth", "760px");

    private static BlockNode Features() =>
        Nodes.Section(
            Heading(Sample(PageKrafterStrings.Samples.WhyChoose)).With(CommonStyles.Align, "center"),
            Spacer("16px"),
            Columns(string.Empty, Feature(Sample(PageKrafterStrings.Samples.Fast)), Feature(Sample(PageKrafterStrings.Samples.Reliable)), Feature(Sample(PageKrafterStrings.Samples.Friendly))));

    private static BlockNode[] Feature(string title) => [Image(), Heading(title, "h3"), Text(Sample(PageKrafterStrings.Samples.ShortText))];

    private static BlockNode ImageAndText() =>
        Nodes.Section(Columns(
                string.Empty,
                [Image()],
                [Heading(Sample(PageKrafterStrings.Samples.TellStory)), Text(Sample(PageKrafterStrings.Samples.TellStoryBody)), Button(Sample(PageKrafterStrings.Samples.FindOutMore))]))
            .With(CommonStyles.Background, "#f8fafc");

    private static BlockNode CallToAction() =>
        Nodes.Section(Columns(
                "2:1",
                [Heading(Sample(PageKrafterStrings.Samples.Ready)).With(CommonStyles.Color, "#ffffff"), Text(Sample(PageKrafterStrings.Samples.ReadyBody))],
                [Button(Sample(PageKrafterStrings.Samples.ContactUs)).With(CommonStyles.Align, "right")]))
            .With(CommonStyles.Background, "#2563eb")
            .With(CommonStyles.Color, "#ffffff")
            .With("verticalAlign", "center");

    private static BlockNode EmailRow(params BlockNode[] children) =>
        Nodes.Section(children).With(CommonStyles.Padding, "24px");

    private static BlockNode EmailFooter() =>
        EmailRow(Text(Sample(PageKrafterStrings.Samples.FooterNote)))
            .With(CommonStyles.Align, "center")
            .With(CommonStyles.Color, "#6b7280");

    private static PageTemplate Section(string id, string name, string category, BlockNode content) =>
        new() { Id = $"builtin-{id}", Name = name, Category = category, Kind = TemplateKind.Section, Mode = DocumentMode.Web, Content = content, IsReadOnly = true };

    private static PageTemplate EmailSection(string id, string name, string category, BlockNode content) =>
        new() { Id = $"builtin-{id}", Name = name, Category = category, Kind = TemplateKind.Section, Mode = DocumentMode.Email, Content = content, IsReadOnly = true };

    private static PageTemplate Page(string id, string name, DocumentMode mode, BlockNode content) =>
        new() { Id = $"builtin-{id}", Name = name, Category = PagesCategory, Kind = TemplateKind.Page, Mode = mode, Content = content, IsReadOnly = true };
}