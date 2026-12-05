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
        [PageKrafterDemoStrings.PageBuilder] = "ページビルダー",
        [PageKrafterDemoStrings.EmailBuilder] = "メールビルダー",
        [PageKrafterDemoStrings.PageBuilderTitle] = "ページビルダー · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "メールビルダー · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "プレビュー · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "ブロックまたはセクションテンプレートをページにドラッグし、ブロックをクリックして編集します。<strong>{0}</strong> グループにはホストが定義したコンテンツゾーンのブロックがあり、<strong>{1}</strong> には Razor コンポーネントとして書かれたコールアウトがあります。",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "同じブロックがインラインスタイルの表として描画されるため、結果はメールクライアントで表示できます。ウェブ専用のブロックはパレットに含まれません。",
        [PageKrafterDemoStrings.OpenSavedPage] = "保存したページを開く",
        [PageKrafterDemoStrings.OpenSavedEmail] = "保存したメールを開く",
        [PageKrafterDemoStrings.SavedAt] = "{0} に保存しました",
        [PageKrafterDemoStrings.Saved] = "保存しました。",
        [PageKrafterDemoStrings.DemoPages] = "デモページ",
        [PageKrafterDemoStrings.SavedPage] = "保存したページ",
        [PageKrafterDemoStrings.SavedEmail] = "保存したメール",
        [PageKrafterDemoStrings.PreviewLead] = "これは書き出した HTML で、サイトが表示するのと同じように表示しています。",
        [PageKrafterDemoStrings.PreviewZones] = "コンテンツゾーンのトークンは、ホストサイトがページを表示するときと同じように、ゾーンの内容に置き換えられています。",
        [PageKrafterDemoStrings.NothingSaved] = "まだ何も保存されていません。ビルダーを開いて保存を押してください。",
        [PageKrafterDemoStrings.GivenName] = "名",
        [PageKrafterDemoStrings.FamilyName] = "姓",
        [PageKrafterDemoStrings.DateOfBirth] = "生年月日",
    };
}