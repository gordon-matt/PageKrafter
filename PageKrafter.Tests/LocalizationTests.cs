using System.Globalization;
using System.Reflection;
using Microsoft.Extensions.Logging.Abstractions;

namespace PageKrafter.Tests;

public sealed class LocalizationTests
{
    [Fact]
    public void Invariant_pack_has_english_for_every_key()
    {
        var pack = new LanguagePackInvariant().LocalizedStrings;
        var keys = typeof(PageKrafterStrings)
            .GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string) && field.Name != "Prefix")
            .Select(field => (string)field.GetRawConstantValue()!);

        foreach (string key in keys)
        {
            Assert.True(pack.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), key);
        }
    }

    [Fact]
    public void Culture_packs_translate_every_invariant_key()
    {
        var invariant = new LanguagePackInvariant().LocalizedStrings;
        string[] cultures =
        [
            "ar", "de-AT", "de-DE", "en", "es-ES", "es-MX", "fr-CA", "fr-FR", "he", "hi", "id", "it",
            "ja", "ko", "nl", "pl", "pt-BR", "pt-PT", "ru", "sv", "tr", "vi", "zh-Hans", "zh-Hant",
        ];

        var packs = typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type != typeof(LanguagePackInvariant) && type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToArray();

        Assert.Equal(cultures.OrderBy(culture => culture, StringComparer.Ordinal), packs.Select(pack => pack.CultureCode).OrderBy(culture => culture, StringComparer.Ordinal));

        foreach (var pack in packs)
        {
            Assert.Equal(invariant.Count, pack.LocalizedStrings.Count);
            foreach (var (key, english) in invariant)
            {
                Assert.True(pack.LocalizedStrings.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), $"{pack.CultureCode} {key}");
                Assert.Equal(english.Contains("{0}", StringComparison.Ordinal), value!.Contains("{0}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{1}", StringComparison.Ordinal), value.Contains("{1}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{2}", StringComparison.Ordinal), value.Contains("{2}", StringComparison.Ordinal));
            }
        }

        Assert.NotEqual(invariant[PageKrafterStrings.Chrome.Save], Pack("fr-FR")[PageKrafterStrings.Chrome.Save]);
        Assert.NotEqual(Pack("fr-FR")[PageKrafterStrings.Chrome.Save], Pack("fr-CA")[PageKrafterStrings.Chrome.Save]);
        Assert.NotEqual(Pack("de-DE")[PageKrafterStrings.Chrome.Blocks], Pack("de-AT")[PageKrafterStrings.Chrome.Blocks]);
        Assert.NotEqual(Pack("es-ES")[PageKrafterStrings.Chrome.PaletteHint], Pack("es-MX")[PageKrafterStrings.Chrome.PaletteHint]);
        Assert.NotEqual(Pack("pt-BR")[PageKrafterStrings.Chrome.Save], Pack("pt-PT")[PageKrafterStrings.Chrome.Save]);
        Assert.NotEqual(Pack("zh-Hans")[PageKrafterStrings.Chrome.Templates], Pack("zh-Hant")[PageKrafterStrings.Chrome.Templates]);
    }

    [Fact]
    public async Task A_request_culture_translates_a_service_message()
    {
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
        try
        {
            var service = new TemplateService([], new InMemoryTemplateStore(), TimeProvider.System, NullLogger<TemplateService>.Instance);
            var result = await service.SaveAsync(new TemplateForm { Name = "", Kind = TemplateKind.Section }, Nodes.Section());

            Assert.Equal(Ardalis.Result.ResultStatus.Invalid, result.Status);
            Assert.Equal(Pack("fr-FR")[PageKrafterStrings.Errors.NeedName], Assert.Single(result.ValidationErrors).ErrorMessage);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public async Task Empty_slots_use_a_translated_drop_hint()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
            string box = await RenderAsync(TestHost.Page(Nodes.Box()));
            string columns = await RenderAsync(TestHost.Page(Nodes.Columns(string.Empty, [], [])));

            Assert.Contains("data-pk-slot-label=\"Drop blocks into this box\"", box);
            Assert.Contains("data-pk-slot-label=\"Drop blocks into the page\"", box);
            Assert.Contains("data-pk-slot-label=\"Drop blocks into Column 1\"", columns);
            Assert.DoesNotContain("data-pk-slot-label=\"Drop blocks into PageKrafter/", box);
            Assert.DoesNotContain("data-pk-slot-label=\"Drop blocks into PageKrafter/", columns);
            string named = await RenderAsync(TestHost.Page(Nodes.Section(Nodes.Heading("Hello"), Nodes.Text("<p>Hi</p>"))));
            Assert.Contains("data-pk-label=\"Heading\"", named);
            Assert.Contains("data-pk-label=\"Text\"", named);
            Assert.Contains("data-pk-label=\"Section\"", named);
            Assert.DoesNotContain("PageKrafter/Blocks.", named);

            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
            string french = await RenderAsync(TestHost.Page(Nodes.Section(Nodes.Box(), Nodes.Heading("Bonjour"), Nodes.Text("<p>Bonjour</p>"))));
            Assert.Contains("data-pk-slot-label=\"Déposez des blocs dans cette boîte\"", french);
            Assert.Contains("data-pk-slot-label=\"Déposez des blocs dans la page\"", french);
            Assert.Contains("data-pk-label=\"Titre\"", french);
            Assert.Contains("data-pk-label=\"Texte\"", french);
            Assert.Contains("data-pk-label=\"Section\"", french);
            Assert.DoesNotContain("PageKrafter/Blocks.", french);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private static Task<string> RenderAsync(PageDocument document) =>
        TestHost.Create().GetRequiredService<PageRenderer>().RenderAsync(document, RenderOptions.Editor with { IncludeBaseStyles = false });

    private static IDictionary<string, string> Pack(string culture) =>
        typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .Single(pack => pack.CultureCode == culture)
            .LocalizedStrings;
}