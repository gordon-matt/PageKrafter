namespace PageKrafter.Blocks.BuiltIn;

/// <summary>Raw markup for things no block covers. It is sanitized, so scripts and event handlers are removed. Disable it with <see cref="PageKrafterOptions.DisabledBlocks"/>.</summary>
public sealed class HtmlBlock : BlockDefinition
{
    /// <inheritdoc/>
    public override string Type => BlockTypes.Html;

    /// <inheritdoc/>
    public override string Label => PageKrafterStrings.Blocks.Html;

    /// <inheritdoc/>
    public override string Category => BlockCategories.Advanced;

    /// <inheritdoc/>
    public override string Icon => BlockIcons.Html;

    /// <inheritdoc/>
    public override string Description => PageKrafterStrings.Blocks.HtmlDescription;

    /// <inheritdoc/>
    public override DocumentMode Modes => DocumentMode.All;

    /// <inheritdoc/>
    public override IReadOnlyList<BlockField> Fields =>
    [
        BlockField.Html("html", PageKrafterStrings.Fields.HtmlMarkup, PageKrafterText.Get(PageKrafterStrings.Samples.CustomHtml)) with
        {
            HelpText = PageKrafterStrings.Fields.HtmlHelp,
            AcceptsTokens = true,
        },
    ];

    /// <inheritdoc/>
    public override ValueTask<string> RenderAsync(BlockRenderContext context) =>
        ValueTask.FromResult($"""<div class="pk-html">{context.RichText("html")}</div>""");
}