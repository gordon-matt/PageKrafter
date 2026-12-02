namespace PageKrafter.Demo.Localization;

/// <summary>PageKrafter demo text for he.</summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <inheritdoc />
    public string? CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [PageKrafterDemoStrings.NoVideoFiles] = "לספריית ההדגמה אין קובצי וידאו.",
        [PageKrafterDemoStrings.NoImageFiles] = "לספריית ההדגמה אין קובצי תמונה.",
        [PageKrafterDemoStrings.NoFiles] = "לספריית ההדגמה אין קבצים.",
        [PageKrafterDemoStrings.ChooseFile] = "בחירת קובץ",
        [PageKrafterDemoStrings.ContentZone] = "אזור תוכן",
        [PageKrafterDemoStrings.ContentZoneDescription] = "מציג את בלוקי התוכן שמשויכים לאזור במערכת ניהול התוכן.",
        [PageKrafterDemoStrings.Zone] = "אזור",
        [PageKrafterDemoStrings.ZoneHelp] = "הוסיפו וסדרו את בלוקי התוכן של האזור במערכת ניהול התוכן.",
        [PageKrafterDemoStrings.ChooseZone] = "בחרו אזור…",
        [PageKrafterDemoStrings.ChooseZoneFirst] = "בחרו אזור לבלוק הזה בהגדרות.",
        [PageKrafterDemoStrings.ZoneBadge] = "אזור: {0}",
        [PageKrafterDemoStrings.Callout] = "הבלטה",
        [PageKrafterDemoStrings.CalloutDescription] = "הערה מודגשת שיכולה להכיל כל בלוק.",
        [PageKrafterDemoStrings.CalloutSlot] = "ההבלטה הזו",
        [PageKrafterDemoStrings.Title] = "כותרת",
        [PageKrafterDemoStrings.Tone] = "גוון",
        [PageKrafterDemoStrings.GoodToKnow] = "כדאי לדעת",
        [PageKrafterDemoStrings.CalloutBody] = "<p>שימו כאן כל בלוק. גררו עוד מהלוח.</p>",
        [PageKrafterDemoStrings.Info] = "מידע",
        [PageKrafterDemoStrings.Success] = "הצלחה",
        [PageKrafterDemoStrings.Warning] = "אזהרה",
        [PageKrafterDemoStrings.Danger] = "סכנה",
        [PageKrafterDemoStrings.CategoryDemo] = "הדגמה",
        [PageKrafterDemoStrings.CategoryCms] = "CMS",
    };
}