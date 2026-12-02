namespace PageKrafter.Localization;

/// <summary>Reads PageKrafter strings for the current UI culture. A host catalog wins when a localizer is passed in.</summary>
internal static class PageKrafterText
{
    private static readonly IStringLocalizer Packs = new LanguagePackLocalizer([]);

    /// <summary>The pack text for <paramref name="key"/>, formatted when <paramref name="arguments"/> is not empty.</summary>
    public static string Get(string key, params object[] arguments) => Format(null, key, arguments);

    /// <summary>
    /// The text for <paramref name="key"/>. <paramref name="localizer"/> is used when the host registered one.
    /// </summary>
    public static string Format(IStringLocalizer? localizer, string key, params object[] arguments)
    {
        var source = localizer ?? Packs;
        return arguments.Length == 0 ? source[key] : source[key, arguments];
    }

    /// <summary>The catalog key for a built-in template id, or <see langword="null"/> for a saved template.</summary>
    public static string? TemplateNameKey(string id) => id switch
    {
        "builtin-two-columns" or "builtin-email-two-columns" => PageKrafterStrings.Templates.TwoColumns,
        "builtin-three-columns" => PageKrafterStrings.Templates.ThreeColumns,
        "builtin-four-columns" => PageKrafterStrings.Templates.FourColumns,
        "builtin-sidebar-left" => PageKrafterStrings.Templates.SidebarLeft,
        "builtin-sidebar-right" => PageKrafterStrings.Templates.SidebarRight,
        "builtin-hero" => PageKrafterStrings.Templates.HeroBanner,
        "builtin-feature-trio" => PageKrafterStrings.Templates.ThreeFeatures,
        "builtin-image-text" => PageKrafterStrings.Templates.ImageAndText,
        "builtin-call-to-action" => PageKrafterStrings.Templates.CallToAction,
        "builtin-blank" => PageKrafterStrings.Templates.BlankPage,
        "builtin-two-column-page" => PageKrafterStrings.Templates.TwoColumnPage,
        "builtin-three-column-page" => PageKrafterStrings.Templates.ThreeColumnPage,
        "builtin-sidebar-page" => PageKrafterStrings.Templates.SidebarPage,
        "builtin-landing-page" => PageKrafterStrings.Templates.LandingPage,
        "builtin-email-hero" => PageKrafterStrings.Templates.HeroImage,
        "builtin-email-button" => PageKrafterStrings.Templates.ButtonRow,
        "builtin-email-footer" => PageKrafterStrings.Templates.Footer,
        "builtin-email-blank" => PageKrafterStrings.Templates.BlankEmail,
        "builtin-email-newsletter" => PageKrafterStrings.Templates.Newsletter,
        _ => null,
    };

    /// <summary>The catalog key for a built-in category, or <see langword="null"/> when the editor typed the category.</summary>
    public static string? CategoryKey(string category) => category switch
    {
        BlockCategories.Layout => PageKrafterStrings.Categories.Layout,
        BlockCategories.Basic => PageKrafterStrings.Categories.Basic,
        BlockCategories.Media => PageKrafterStrings.Categories.Media,
        BlockCategories.Advanced => PageKrafterStrings.Categories.Advanced,
        BuiltInTemplateProvider.LayoutCategory => PageKrafterStrings.TemplateCats.Layouts,
        BuiltInTemplateProvider.ContentCategory => PageKrafterStrings.TemplateCats.Content,
        BuiltInTemplateProvider.PagesCategory => PageKrafterStrings.TemplateCats.StarterPages,
        TemplateService.SavedCategory => PageKrafterStrings.TemplateCats.MyTemplates,
        _ => null,
    };
}