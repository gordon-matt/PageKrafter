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
        [PageKrafterDemoStrings.PageBuilder] = "페이지 빌더",
        [PageKrafterDemoStrings.EmailBuilder] = "이메일 빌더",
        [PageKrafterDemoStrings.PageBuilderTitle] = "페이지 빌더 · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "이메일 빌더 · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "미리 보기 · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "블록이나 섹션 템플릿을 페이지로 끌어온 다음 블록을 클릭해 편집하세요. <strong>{0}</strong> 그룹에는 호스트가 정의한 콘텐츠 영역 블록이 있고, <strong>{1}</strong>에는 Razor 구성 요소로 작성된 콜아웃이 있습니다.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "같은 블록이 인라인 스타일의 표로 렌더링되므로 결과가 이메일 클라이언트에서 동작합니다. 웹 전용 블록은 팔레트에 없습니다.",
        [PageKrafterDemoStrings.OpenSavedPage] = "저장된 페이지 열기",
        [PageKrafterDemoStrings.OpenSavedEmail] = "저장된 이메일 열기",
        [PageKrafterDemoStrings.SavedAt] = "{0}에 저장됨",
        [PageKrafterDemoStrings.Saved] = "저장했습니다.",
        [PageKrafterDemoStrings.DemoPages] = "데모 페이지",
        [PageKrafterDemoStrings.SavedPage] = "저장된 페이지",
        [PageKrafterDemoStrings.SavedEmail] = "저장된 이메일",
        [PageKrafterDemoStrings.PreviewLead] = "내보낸 HTML이며, 사이트가 보여주는 방식 그대로 표시합니다.",
        [PageKrafterDemoStrings.PreviewZones] = "콘텐츠 영역 토큰은 호스트 사이트가 페이지를 보여줄 때처럼 영역의 내용으로 바뀌었습니다.",
        [PageKrafterDemoStrings.NothingSaved] = "아직 저장된 내용이 없습니다. 빌더를 열고 저장을 누르세요.",
        [PageKrafterDemoStrings.GivenName] = "이름",
        [PageKrafterDemoStrings.FamilyName] = "성",
        [PageKrafterDemoStrings.DateOfBirth] = "생년월일",
    };
}