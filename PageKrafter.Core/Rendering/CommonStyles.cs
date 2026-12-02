namespace PageKrafter.Rendering;

/// <summary>
/// Style fields shared by every block that opts in. The renderer applies them to the block's root
/// element, so host blocks get spacing, colours and visibility without writing any code.
/// </summary>
public static class CommonStyles
{
    /// <summary>The padding prop. The value is <c>_padding</c>.</summary>
    public const string Padding = "_padding";

    /// <summary>The margin prop. The value is <c>_margin</c>.</summary>
    public const string Margin = "_margin";

    /// <summary>The background color prop. The value is <c>_background</c>.</summary>
    public const string Background = "_background";

    /// <summary>The text color prop. The value is <c>_color</c>.</summary>
    public const string Color = "_color";

    /// <summary>The text alignment prop. The value is <c>_align</c>.</summary>
    public const string Align = "_align";

    /// <summary>The corner radius prop. The value is <c>_radius</c>.</summary>
    public const string Radius = "_radius";

    /// <summary>The extra CSS class prop. The value is <c>_class</c>.</summary>
    public const string CssClass = "_class";

    /// <summary>The element id prop. The value is <c>_anchor</c>.</summary>
    public const string Anchor = "_anchor";

    /// <summary>The web-only visibility prop. The value is <c>_hide</c>. <c>mobile</c> adds <c>pk-hide-mobile</c>, and <c>desktop</c> adds <c>pk-hide-desktop</c>.</summary>
    public const string Hide = "_hide";

    /// <summary>The shared inspector fields. Visibility is offered for web documents only.</summary>
    public static IReadOnlyList<BlockField> Fields { get; } =
    [
        BlockField.Text(Padding, PageKrafterStrings.Fields.Padding, group: FieldGroups.Style) with { Placeholder = PageKrafterStrings.Fields.PaddingHint },
        BlockField.Text(Margin, PageKrafterStrings.Fields.Margin, group: FieldGroups.Style) with { Placeholder = PageKrafterStrings.Fields.MarginHint },
        BlockField.Color(Background, PageKrafterStrings.Fields.Background),
        BlockField.Color(Color, PageKrafterStrings.Fields.TextColor),
        BlockField.Select(Align, PageKrafterStrings.Fields.Alignment, string.Empty, (string.Empty, PageKrafterStrings.Fields.AlignDefault), ("left", PageKrafterStrings.Fields.Left), ("center", PageKrafterStrings.Fields.Center), ("right", PageKrafterStrings.Fields.Right), ("justify", PageKrafterStrings.Fields.Justify)) with { Group = FieldGroups.Style },
        BlockField.Text(Radius, PageKrafterStrings.Fields.Radius, group: FieldGroups.Style) with { Placeholder = PageKrafterStrings.Fields.RadiusHint },
        BlockField.Text(CssClass, PageKrafterStrings.Fields.CssClasses, group: FieldGroups.Advanced) with { HelpText = PageKrafterStrings.Fields.CssHelp },
        BlockField.Text(Anchor, PageKrafterStrings.Fields.Anchor, group: FieldGroups.Advanced) with { HelpText = PageKrafterStrings.Fields.AnchorHelp },
        BlockField.Select(Hide, PageKrafterStrings.Fields.Visibility, string.Empty, (string.Empty, PageKrafterStrings.Fields.AlwaysVisible), ("mobile", PageKrafterStrings.Fields.HideMobile), ("desktop", PageKrafterStrings.Fields.HideDesktop)) with { Group = FieldGroups.Advanced, Modes = DocumentMode.Web },
    ];

    internal static ResolvedStyles Resolve(BlockNode node, DocumentMode mode, IReadOnlyCollection<string> skip)
    {
        string Read(string name)
        {
            return skip.Contains(name) ? string.Empty : node.Get(name) ?? string.Empty;
        }

        string style = Css.Declarations(
            ("padding", Read(Padding)),
            ("margin", Read(Margin)),
            ("background-color", Read(Background)),
            ("color", Read(Color)),
            ("text-align", Read(Align)),
            ("border-radius", Read(Radius)));

        string cssClass = Css.ClassNames(Read(CssClass));
        if (mode == DocumentMode.Web)
        {
            string hide = Read(Hide) switch
            {
                "mobile" => "pk-hide-mobile",
                "desktop" => "pk-hide-desktop",
                _ => string.Empty,
            };

            cssClass = string.Join(' ', new[] { cssClass, hide }.Where(part => part.Length > 0));
        }

        return new ResolvedStyles(cssClass, style, Css.Identifier(Read(Anchor)));
    }

    internal readonly record struct ResolvedStyles(string CssClass, string Style, string Id);
}