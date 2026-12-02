namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for es-ES.</summary>
[LocalizePack]
public sealed class LanguagePackEsES : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "es-ES";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "La biblioteca de demostración no tiene archivos de vídeo.",
        [PageKrafterDemoStrings.NoImageFiles] = "La biblioteca de demostración no tiene archivos de imagen.",
        [PageKrafterDemoStrings.NoFiles] = "La biblioteca de demostración no tiene archivos.",
        [PageKrafterDemoStrings.ChooseFile] = "Elegir un archivo",
        [PageKrafterDemoStrings.ContentZone] = "Zona de contenido",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Muestra los bloques de contenido asignados a una zona del CMS.",
        [PageKrafterDemoStrings.Zone] = "Zona",
        [PageKrafterDemoStrings.ZoneHelp] = "Añada y ordene los bloques de contenido de la zona en el CMS.",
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