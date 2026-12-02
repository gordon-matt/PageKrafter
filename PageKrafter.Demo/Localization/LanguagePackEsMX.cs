namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for es-MX.</summary>
[LocalizePack]
public sealed class LanguagePackEsMX : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "es-MX";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "La biblioteca de demostración no tiene archivos de video.",
        [PageKrafterDemoStrings.NoImageFiles] = "La biblioteca de demostración no tiene archivos de imagen.",
        [PageKrafterDemoStrings.NoFiles] = "La biblioteca de demostración no tiene archivos.",
        [PageKrafterDemoStrings.ChooseFile] = "Elegir un archivo",
        [PageKrafterDemoStrings.ContentZone] = "Zona de contenido",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Muestra los bloques de contenido asignados a una zona del CMS.",
        [PageKrafterDemoStrings.Zone] = "Zona",
        [PageKrafterDemoStrings.ZoneHelp] = "Agregue y ordene los bloques de contenido de la zona en el CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Elija una zona…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Elija una zona para este bloque en la configuración.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zona: {0}",
        [PageKrafterDemoStrings.Callout] = "Aviso",
        [PageKrafterDemoStrings.CalloutDescription] = "Una nota destacada que puede contener cualquier bloque.",
        [PageKrafterDemoStrings.CalloutSlot] = "este aviso",
        [PageKrafterDemoStrings.Title] = "Título",
        [PageKrafterDemoStrings.Tone] = "Tono",
        [PageKrafterDemoStrings.GoodToKnow] = "Conviene saberlo",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Ponga aquí cualquier bloque. Arrastre más desde la paleta.</p>",
        [PageKrafterDemoStrings.Info] = "Información",
        [PageKrafterDemoStrings.Success] = "Correcto",
        [PageKrafterDemoStrings.Warning] = "Advertencia",
        [PageKrafterDemoStrings.Danger] = "Peligro",
        [PageKrafterDemoStrings.CategoryDemo] = "Demostración",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}