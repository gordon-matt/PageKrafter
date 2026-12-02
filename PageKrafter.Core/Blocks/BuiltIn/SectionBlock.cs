namespace PageKrafter.Blocks.BuiltIn;

/// <summary>A full-width band with a centred content area. Most pages are a stack of these.</summary>
public sealed class SectionBlock : BlockDefinition
{
    private static readonly IReadOnlyList<SlotDefinition> Slots = [new(SlotDefinition.Default, PageKrafterStrings.Slots.Section)];

    /// <inheritdoc/>
    public override string Type => BlockTypes.Section;

    /// <inheritdoc/>
    public override string Label => PageKrafterStrings.Blocks.Section;

    /// <inheritdoc/>
    public override string Category => BlockCategories.Layout;

    /// <inheritdoc/>
    public override string Icon => BlockIcons.Section;

    /// <inheritdoc/>
    public override string Description => PageKrafterStrings.Blocks.SectionDescription;

    /// <inheritdoc/>
    public override int Order => 0;

    /// <inheritdoc/>
    public override DocumentMode Modes => DocumentMode.All;

    /// <inheritdoc/>
    public override IReadOnlyList<BlockField> Fields { get; } =
    [
        BlockField.Text("maxWidth", PageKrafterStrings.Fields.SectionWidth, "1140px") with { Modes = DocumentMode.Web, HelpText = PageKrafterStrings.Fields.SectionWidthHelp },
        BlockField.Checkbox("fullWidth", PageKrafterStrings.Fields.SectionFullWidth) with { Modes = DocumentMode.Web },
        BlockField.Image("backgroundImage", PageKrafterStrings.Fields.BackgroundImage) with { Modes = DocumentMode.Web },
        BlockField.Text("minHeight", PageKrafterStrings.Fields.MinHeight) with { Placeholder = PageKrafterStrings.Fields.MinHeightHint, Modes = DocumentMode.Web },
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<SlotDefinition> GetSlots(BlockNode node) => Slots;

    /// <inheritdoc/>
    public override IReadOnlyCollection<string> SelfAppliedStyles(DocumentMode mode) =>
        mode == DocumentMode.Email ? EmailMarkup.CellStyles : [];

    /// <inheritdoc/>
    public override BlockNode Create() => base.Create().Set(CommonStyles.Padding, "48px 16px");

    /// <inheritdoc/>
    public override async ValueTask<string> RenderAsync(BlockRenderContext context)
    {
        string children = await context.RenderSlotAsync();
        if (context.IsEmail)
        {
            return $"""<table {EmailMarkup.Table} class="pk-section"><tr><td style="{Html.Encode(EmailMarkup.CellStyle(context, "24px"))}"{context.SlotAttributes()}>{children}</td></tr></table>""";
        }

        string outer = Css.Declarations(
            ("background-image", Css.UrlValue(context.Value("backgroundImage"))),
            ("min-height", context.Value("minHeight")));

        string inner = Css.Declarations(("max-width", context.Bool("fullWidth") ? "none" : context.Value("maxWidth")));
        return $"""<section class="pk-section" style="{Html.Encode(outer)}"><div class="pk-container" style="{Html.Encode(inner)}"{context.SlotAttributes()}>{children}</div></section>""";
    }
}