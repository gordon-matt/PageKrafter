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
        [PageKrafterDemoStrings.PageBuilder] = "בונה דפים",
        [PageKrafterDemoStrings.EmailBuilder] = "בונה דואר",
        [PageKrafterDemoStrings.PageBuilderTitle] = "בונה דפים · PageKrafter",
        [PageKrafterDemoStrings.EmailBuilderTitle] = "בונה דואר · PageKrafter",
        [PageKrafterDemoStrings.PreviewTitle] = "תצוגה מקדימה · PageKrafter",
        [PageKrafterDemoStrings.PageBuilderIntro] = "גררו בלוקים או תבניות מקטע אל הדף, ואז לחצו על בלוק כדי לערוך אותו. הקבוצה <strong>{0}</strong> מציגה בלוק אזור תוכן שהמארח מגדיר, ו-<strong>{1}</strong> מכילה הבלטה שנכתבה כרכיב Razor.",
        [PageKrafterDemoStrings.EmailBuilderIntro] = "אותם בלוקים מוצגים כטבלאות עם סגנונות מוטמעים, כך שהתוצאה עובדת בלקוחות דואר. בלוקים שמיועדים לאתר בלבד אינם בלוח.",
        [PageKrafterDemoStrings.OpenSavedPage] = "פתיחת הדף השמור",
        [PageKrafterDemoStrings.OpenSavedEmail] = "פתיחת הדואר השמור",
        [PageKrafterDemoStrings.SavedAt] = "נשמר ב-{0}",
        [PageKrafterDemoStrings.Saved] = "נשמר.",
        [PageKrafterDemoStrings.DemoPages] = "דפי הדגמה",
        [PageKrafterDemoStrings.SavedPage] = "דף שמור",
        [PageKrafterDemoStrings.SavedEmail] = "דואר שמור",
        [PageKrafterDemoStrings.PreviewLead] = "זהו ה-HTML שיוצא, מוצג כפי שאתר היה מציג אותו.",
        [PageKrafterDemoStrings.PreviewZones] = "אסימוני אזור התוכן הוחלפו בתוכן האזור, כפי שאתר מארח עושה בעת הצגת הדף.",
        [PageKrafterDemoStrings.NothingSaved] = "עדיין לא נשמר דבר. פתחו את הבונה ולחצו על שמירה.",
        [PageKrafterDemoStrings.GivenName] = "שם פרטי",
        [PageKrafterDemoStrings.FamilyName] = "שם משפחה",
        [PageKrafterDemoStrings.DateOfBirth] = "תאריך לידה",
    };
}