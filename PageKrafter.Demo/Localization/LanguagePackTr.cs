namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for tr.</summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "Demo kitaplığında video dosyası yok.",
        [PageKrafterDemoStrings.NoImageFiles] = "Demo kitaplığında görsel dosyası yok.",
        [PageKrafterDemoStrings.NoFiles] = "Demo kitaplığında dosya yok.",
        [PageKrafterDemoStrings.ChooseFile] = "Dosya seç",
        [PageKrafterDemoStrings.ContentZone] = "İçerik alanı",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Bir CMS alanına atanmış içerik bloklarını gösterir.",
        [PageKrafterDemoStrings.Zone] = "Alan",
        [PageKrafterDemoStrings.ZoneHelp] = "Alanın içerik bloklarını CMS'de ekleyin ve sıralayın.",
        [PageKrafterDemoStrings.ChooseZone] = "Bir alan seçin…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Ayarlarda bu blok için bir alan seçin.",
        [PageKrafterDemoStrings.ZoneBadge] = "Alan: {0}",
        [PageKrafterDemoStrings.Callout] = "Vurgu",
        [PageKrafterDemoStrings.CalloutDescription] = "İstediğiniz blokları tutabilen vurgulu bir not.",
        [PageKrafterDemoStrings.CalloutSlot] = "bu vurguyu",
        [PageKrafterDemoStrings.Title] = "Başlık",
        [PageKrafterDemoStrings.Tone] = "Ton",
        [PageKrafterDemoStrings.GoodToKnow] = "Bilmekte fayda var",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Buraya istediğiniz blokları koyun. Paletten daha fazlasını sürükleyin.</p>",
        [PageKrafterDemoStrings.Info] = "Bilgi",
        [PageKrafterDemoStrings.Success] = "Başarılı",
        [PageKrafterDemoStrings.Warning] = "Uyarı",
        [PageKrafterDemoStrings.Danger] = "Tehlike",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
        [PageKrafterDemoStrings.PageBuilder] = "Sayfa oluşturucu",
        [PageKrafterDemoStrings.EmailBuilder] = "E-posta oluşturucu",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Sayfa oluşturucu · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "E-posta oluşturucu · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Önizleme · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Blokları veya bölüm şablonlarını sayfaya sürükleyin, sonra düzenlemek için bir bloğa tıklayın. <strong>{0}</strong> grubu ana uygulamanın tanımladığı bir içerik alanı bloğu gösterir ve <strong>{1}</strong> Razor bileşeni olarak yazılmış bir vurgu içerir.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Aynı bloklar satır içi stillerle tablolar olarak işlenir, böylece sonuç e-posta istemcilerinde çalışır. Yalnızca web'e özel bloklar palette yoktur.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Kayıtlı sayfayı aç",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Kayıtlı e-postayı aç",
        [PageKrafterDemoStrings.SavedAt] = "{0} saatinde kaydedildi",
        [PageKrafterDemoStrings.Saved] = "Kaydedildi.",
        [PageKrafterDemoStrings.DemoPages] = "Demo sayfaları",
        [PageKrafterDemoStrings.SavedPage] = "Kayıtlı sayfa",
        [PageKrafterDemoStrings.SavedEmail] = "Kayıtlı e-posta",
        [PageKrafterDemoStrings.PreviewLead] = "Bu, dışa aktarılan HTML'dir ve bir sitenin göstereceği şekilde gösterilir.",
        [PageKrafterDemoStrings.PreviewZones] = "İçerik alanı belirteçleri, barındıran sitenin sayfayı gösterirken yapacağı gibi alanın içeriğiyle değiştirildi.",
        [PageKrafterDemoStrings.NothingSaved] = "Henüz bir şey kaydedilmedi. Oluşturucuyu açın ve Kaydet'e basın.",
        [PageKrafterDemoStrings.GivenName] = "Ad",
        [PageKrafterDemoStrings.FamilyName] = "Soyad",
        [PageKrafterDemoStrings.DateOfBirth] = "Doğum tarihi",
    };
}