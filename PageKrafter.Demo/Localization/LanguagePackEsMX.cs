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
        [PageKrafterDemoStrings.PageBuilder] = "Editor de páginas",
        [PageKrafterDemoStrings.EmailBuilder] = "Editor de correo",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Editor de páginas · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Editor de correo · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Vista previa · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Arrastre bloques o plantillas de sección a la página y luego haga clic en un bloque para editarlo. El grupo <strong>{0}</strong> muestra un bloque de zona de contenido definido por el host, y <strong>{1}</strong> contiene un aviso escrito como componente Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Los mismos bloques se representan como tablas con estilos en línea, para que el resultado funcione en los clientes de correo. Los bloques exclusivos de la web quedan fuera de la paleta.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Abrir la página guardada",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Abrir el correo guardado",
        [PageKrafterDemoStrings.SavedAt] = "Guardado a las {0}",
        [PageKrafterDemoStrings.Saved] = "Guardado.",
        [PageKrafterDemoStrings.DemoPages] = "Páginas de demostración",
        [PageKrafterDemoStrings.SavedPage] = "Página guardada",
        [PageKrafterDemoStrings.SavedEmail] = "Correo guardado",
        [PageKrafterDemoStrings.PreviewLead] = "Este es el HTML exportado, mostrado como lo mostraría un sitio.",
        [PageKrafterDemoStrings.PreviewZones] = "Los tokens de zona de contenido se reemplazaron por el contenido de la zona, como lo haría un sitio anfitrión al mostrar la página.",
        [PageKrafterDemoStrings.NothingSaved] = "Aún no se ha guardado nada. Abra el editor y presione Guardar.",
        [PageKrafterDemoStrings.GivenName] = "Nombre",
        [PageKrafterDemoStrings.FamilyName] = "Apellido",
        [PageKrafterDemoStrings.DateOfBirth] = "Fecha de nacimiento",
    };
}