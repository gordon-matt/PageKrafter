namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for ko.</summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "데모 라이브러리에 동영상 파일이 없습니다.",
        [PageKrafterDemoStrings.NoImageFiles] = "데모 라이브러리에 이미지 파일이 없습니다.",
        [PageKrafterDemoStrings.NoFiles] = "데모 라이브러리에 파일이 없습니다.",
        [PageKrafterDemoStrings.ChooseFile] = "파일 선택",
        [PageKrafterDemoStrings.ContentZone] = "콘텐츠 영역",
        [PageKrafterDemoStrings.ContentZoneDescription] = "CMS 영역에 지정된 콘텐츠 블록을 표시합니다.",
        [PageKrafterDemoStrings.Zone] = "영역",
        [PageKrafterDemoStrings.ZoneHelp] = "CMS에서 영역의 콘텐츠 블록을 추가하고 순서를 정하세요.",
        [PageKrafterDemoStrings.ChooseZone] = "영역 선택…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "설정에서 이 블록의 영역을 선택하세요.",
        [PageKrafterDemoStrings.ZoneBadge] = "영역: {0}",
        [PageKrafterDemoStrings.Callout] = "콜아웃",
        [PageKrafterDemoStrings.CalloutDescription] = "어떤 블록이든 담을 수 있는 강조 메모입니다.",
        [PageKrafterDemoStrings.CalloutSlot] = "이 콜아웃",
        [PageKrafterDemoStrings.Title] = "제목",
        [PageKrafterDemoStrings.Tone] = "톤",
        [PageKrafterDemoStrings.GoodToKnow] = "알아 두면 좋아요",
        [PageKrafterDemoStrings.CalloutBody] = "<p>여기에 원하는 블록을 넣으세요. 팔레트에서 더 끌어 오세요.</p>",
        [PageKrafterDemoStrings.Info] = "정보",
        [PageKrafterDemoStrings.Success] = "성공",
        [PageKrafterDemoStrings.Warning] = "경고",
        [PageKrafterDemoStrings.Danger] = "위험",
        [PageKrafterDemoStrings.CategoryDemo] = "데모",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}