namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for ja.</summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "デモライブラリに動画ファイルはありません。",
        [PageKrafterDemoStrings.NoImageFiles] = "デモライブラリに画像ファイルはありません。",
        [PageKrafterDemoStrings.NoFiles] = "デモライブラリにファイルはありません。",
        [PageKrafterDemoStrings.ChooseFile] = "ファイルを選択",
        [PageKrafterDemoStrings.ContentZone] = "コンテンツゾーン",
        [PageKrafterDemoStrings.ContentZoneDescription] = "CMSゾーンに割り当てられたコンテンツブロックを表示します。",
        [PageKrafterDemoStrings.Zone] = "ゾーン",
        [PageKrafterDemoStrings.ZoneHelp] = "CMSでゾーンのコンテンツブロックを追加して並べ替えます。",
        [PageKrafterDemoStrings.ChooseZone] = "ゾーンを選択…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "設定でこのブロックのゾーンを選択してください。",
        [PageKrafterDemoStrings.ZoneBadge] = "ゾーン: {0}",
        [PageKrafterDemoStrings.Callout] = "コールアウト",
        [PageKrafterDemoStrings.CalloutDescription] = "任意のブロックを入れられる強調されたメモです。",
        [PageKrafterDemoStrings.CalloutSlot] = "このコールアウト",
        [PageKrafterDemoStrings.Title] = "タイトル",
        [PageKrafterDemoStrings.Tone] = "トーン",
        [PageKrafterDemoStrings.GoodToKnow] = "知っておくと便利",
        [PageKrafterDemoStrings.CalloutBody] = "<p>ここに任意のブロックを置きます。パレットからさらにドラッグしてください。</p>",
        [PageKrafterDemoStrings.Info] = "情報",
        [PageKrafterDemoStrings.Success] = "成功",
        [PageKrafterDemoStrings.Warning] = "警告",
        [PageKrafterDemoStrings.Danger] = "危険",
        [PageKrafterDemoStrings.CategoryDemo] = "デモ",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}