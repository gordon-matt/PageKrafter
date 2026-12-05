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
        [PageKrafterDemoStrings.PageBuilder] = "Конструктор страниц",
        [PageKrafterDemoStrings.EmailBuilder] = "Конструктор писем",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Конструктор страниц · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Конструктор писем · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Просмотр · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Перетащите блоки или шаблоны разделов на страницу, затем щелкните блок, чтобы изменить его. Группа <strong>{0}</strong> показывает блок зоны содержимого, заданный приложением, а <strong>{1}</strong> содержит выноску, написанную как компонент Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Те же блоки выводятся таблицами со встроенными стилями, поэтому результат работает в почтовых клиентах. Блоки только для сайта отсутствуют в палитре.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Открыть сохраненную страницу",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Открыть сохраненное письмо",
        [PageKrafterDemoStrings.SavedAt] = "Сохранено в {0}",
        [PageKrafterDemoStrings.Saved] = "Сохранено.",
        [PageKrafterDemoStrings.DemoPages] = "Демонстрационные страницы",
        [PageKrafterDemoStrings.SavedPage] = "Сохраненная страница",
        [PageKrafterDemoStrings.SavedEmail] = "Сохраненное письмо",
        [PageKrafterDemoStrings.PreviewLead] = "Это экспортированный HTML, показанный так, как его показал бы сайт.",
        [PageKrafterDemoStrings.PreviewZones] = "Токены зоны содержимого заменены содержимым зоны, как это делает сайт-хост при показе страницы.",
        [PageKrafterDemoStrings.NothingSaved] = "Пока ничего не сохранено. Откройте конструктор и нажмите «Сохранить».",
        [PageKrafterDemoStrings.GivenName] = "Имя",
        [PageKrafterDemoStrings.FamilyName] = "Фамилия",
        [PageKrafterDemoStrings.DateOfBirth] = "Дата рождения",
    };
}