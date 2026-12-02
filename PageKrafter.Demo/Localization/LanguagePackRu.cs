namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for ru.</summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "В демонстрационной библиотеке нет видеофайлов.",
        [PageKrafterDemoStrings.NoImageFiles] = "В демонстрационной библиотеке нет файлов изображений.",
        [PageKrafterDemoStrings.NoFiles] = "В демонстрационной библиотеке нет файлов.",
        [PageKrafterDemoStrings.ChooseFile] = "Выбрать файл",
        [PageKrafterDemoStrings.ContentZone] = "Зона содержимого",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Показывает блоки содержимого, назначенные зоне CMS.",
        [PageKrafterDemoStrings.Zone] = "Зона",
        [PageKrafterDemoStrings.ZoneHelp] = "Добавляйте и упорядочивайте блоки содержимого зоны в CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Выберите зону…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Выберите зону для этого блока в параметрах.",
        [PageKrafterDemoStrings.ZoneBadge] = "Зона: {0}",
        [PageKrafterDemoStrings.Callout] = "Выноска",
        [PageKrafterDemoStrings.CalloutDescription] = "Выделенная заметка, в которую можно поместить любые блоки.",
        [PageKrafterDemoStrings.CalloutSlot] = "эту выноску",
        [PageKrafterDemoStrings.Title] = "Заголовок",
        [PageKrafterDemoStrings.Tone] = "Тон",
        [PageKrafterDemoStrings.GoodToKnow] = "Полезно знать",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Поместите сюда любые блоки. Перетащите ещё с панели.</p>",
        [PageKrafterDemoStrings.Info] = "Сведения",
        [PageKrafterDemoStrings.Success] = "Успех",
        [PageKrafterDemoStrings.Warning] = "Предупреждение",
        [PageKrafterDemoStrings.Danger] = "Опасность",
        [PageKrafterDemoStrings.CategoryDemo] = "Демо",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}