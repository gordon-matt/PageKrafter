namespace PageKrafter.Blocks.BuiltIn;

/// <summary>A plain box for grouping blocks, for example a card inside a column.</summary>
public sealed class ContainerBlock : BlockDefinition
{
    private static readonly IReadOnlyList<SlotDefinition> Slots = [new(SlotDefinition.Default, PageKrafterStrings.Slots.Box)];

    /// <inheritdoc/>
    public override string Type => BlockTypes.Container;

    /// <inheritdoc/>
    public override string Label => PageKrafterStrings.Blocks.Box;

    /// <inheritdoc/>
    public override string Category => BlockCategories.Layout;

    /// <inheritdoc/>
    public override string Icon => BlockIcons.Container;

    /// <inheritdoc/>
    public override string Description => PageKrafterStrings.Blocks.BoxDescription;

    /// <inheritdoc/>
    public override int Order => 2;

    /// <inheritdoc/>
    public override DocumentMode Modes => DocumentMode.All;

    /// <inheritdoc/>
    public override IReadOnlyList<BlockField> Fields { get; } =
    [
        BlockField.Select("tag", PageKrafterStrings.Fields.Element, "div", ("div", "div"), ("article", "article"), ("aside", "aside"), ("header", "header"), ("footer", "footer"), ("nav", "nav")) with { Modes = DocumentMode.Web, Group = FieldGroups.Advanced },
        BlockField.Text("maxWidth", PageKrafterStrings.Fields.BoxMaxWidth) with { Placeholder = PageKrafterStrings.Fields.BoxMaxWidthHint, Modes = DocumentMode.Web },
        BlockField.Text("border", PageKrafterStrings.Fields.Border, group: FieldGroups.Style) with { Placeholder = PageKrafterStrings.Fields.BorderHint },
        BlockField.Text("shadow", PageKrafterStrings.Fields.Shadow, group: FieldGroups.Style) with { Placeholder = PageKrafterStrings.Fields.ShadowHint, Modes = DocumentMode.Web },
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<SlotDefinition> GetSlots(BlockNode node) => Slots;

    /// <inheritdoc/>
    public override IReadOnlyCollection<string> SelfAppliedStyles(DocumentMode mode) =>
        mode == DocumentMode.Email ? EmailMarkup.CellStyles : [];

    /// <inheritdoc/>
    public override BlockNode Create() => base.Create().Set(CommonStyles.Padding, "16px");

    /// <inheritdoc/>
    public override async ValueTask<string> RenderAsync(BlockRenderContext context)
    {
        string children = await context.RenderSlotAsync();
        if (context.IsEmail)
        {
            string cell = EmailMarkup.CellStyle(context) + Css.Declarations(("border", context.Value("border")));
            return $"""<table {EmailMarkup.Table} class="pk-box"><tr><td style="{Html.Encode(cell)}"{context.SlotAttributes()}>{children}</td></tr></table>""";
        }

        string tag = context.Value("tag") is "article" or "aside" or "header" or "footer" or "nav" ? context.Value("tag") : "div";
        string maxWidth = context.Style("maxWidth");
        string style = Css.Declarations(
            ("max-width", maxWidth),
            ("margin-left", maxWidth.Length > 0 ? "auto" : string.Empty),
            ("margin-right", maxWidth.Length > 0 ? "auto" : string.Empty),
            ("border", context.Value("border")),
            ("box-shadow", context.Value("shadow")));

        return $"""<{tag} class="pk-box" style="{Html.Encode(style)}"{context.SlotAttributes()}>{children}</{tag}>""";
    }
}