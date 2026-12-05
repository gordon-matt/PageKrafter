namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for id.</summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "Pustaka demo tidak memiliki file video.",
        [PageKrafterDemoStrings.NoImageFiles] = "Pustaka demo tidak memiliki file gambar.",
        [PageKrafterDemoStrings.NoFiles] = "Pustaka demo tidak memiliki file.",
        [PageKrafterDemoStrings.ChooseFile] = "Pilih file",
        [PageKrafterDemoStrings.ContentZone] = "Zona konten",
        [PageKrafterDemoStrings.ContentZoneDescription] = "Menampilkan blok konten yang ditetapkan ke zona CMS.",
        [PageKrafterDemoStrings.Zone] = "Zona",
        [PageKrafterDemoStrings.ZoneHelp] = "Tambahkan dan urutkan blok konten zona di CMS.",
        [PageKrafterDemoStrings.ChooseZone] = "Pilih zona…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "Pilih zona untuk blok ini di pengaturan.",
        [PageKrafterDemoStrings.ZoneBadge] = "Zona: {0}",
        [PageKrafterDemoStrings.Callout] = "Catatan",
        [PageKrafterDemoStrings.CalloutDescription] = "Catatan yang disorot dan dapat menampung blok apa pun.",
        [PageKrafterDemoStrings.CalloutSlot] = "catatan ini",
        [PageKrafterDemoStrings.Title] = "Judul",
        [PageKrafterDemoStrings.Tone] = "Nada",
        [PageKrafterDemoStrings.GoodToKnow] = "Baik untuk diketahui",
        [PageKrafterDemoStrings.CalloutBody] = "<p>Letakkan blok apa pun di sini. Seret lagi dari palet.</p>",
        [PageKrafterDemoStrings.Info] = "Info",
        [PageKrafterDemoStrings.Success] = "Berhasil",
        [PageKrafterDemoStrings.Warning] = "Peringatan",
        [PageKrafterDemoStrings.Danger] = "Bahaya",
        [PageKrafterDemoStrings.CategoryDemo] = "Demo",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
        [PageKrafterDemoStrings.PageBuilder] = "Pembuat halaman",
        [PageKrafterDemoStrings.EmailBuilder] = "Pembuat email",
        [PageKrafterDemoStrings.PageBuilderTitle] = "Pembuat halaman · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "Pembuat email · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "Pratinjau · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "Seret blok atau templat bagian ke halaman, lalu klik blok untuk menyuntingnya. Grup <strong>{0}</strong> menampilkan blok zona konten yang ditentukan host, dan <strong>{1}</strong> berisi keterangan yang ditulis sebagai komponen Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "Blok yang sama dirender sebagai tabel dengan gaya sebaris, sehingga hasilnya berfungsi di klien email. Blok khusus web tidak ada di palet.",
        [PageKrafterDemoStrings.OpenSavedPage] = "Buka halaman tersimpan",
        [PageKrafterDemoStrings.OpenSavedEmail] = "Buka email tersimpan",
        [PageKrafterDemoStrings.SavedAt] = "Disimpan pukul {0}",
        [PageKrafterDemoStrings.Saved] = "Tersimpan.",
        [PageKrafterDemoStrings.DemoPages] = "Halaman demo",
        [PageKrafterDemoStrings.SavedPage] = "Halaman tersimpan",
        [PageKrafterDemoStrings.SavedEmail] = "Email tersimpan",
        [PageKrafterDemoStrings.PreviewLead] = "Ini adalah HTML yang diekspor, ditampilkan seperti situs akan menampilkannya.",
        [PageKrafterDemoStrings.PreviewZones] = "Token zona konten telah diganti dengan konten zona, seperti yang dilakukan situs host saat menampilkan halaman.",
        [PageKrafterDemoStrings.NothingSaved] = "Belum ada yang disimpan. Buka pembuat dan tekan Simpan.",
        [PageKrafterDemoStrings.GivenName] = "Nama depan",
        [PageKrafterDemoStrings.FamilyName] = "Nama keluarga",
        [PageKrafterDemoStrings.DateOfBirth] = "Tanggal lahir",
    };
}