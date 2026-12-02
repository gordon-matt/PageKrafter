namespace PageKrafter.Blocks.BuiltIn;

/// <summary>A heading from h1 to h6, for web pages and emails. Double-clicking it edits the text, and the field accepts tokens.</summary>
public sealed class HeadingBlock : BlockDefinition
{
    /// <inheritdoc/>
    public override string Type => BlockTypes.Heading;

    /// <inheritdoc/>
    public override string Label => PageKrafterStrings.Blocks.Heading;

    /// <inheritdoc/>
    public override string Icon => BlockIcons.Heading;

    /// <inheritdoc/>
    public override int Order => 0;

    /// <inheritdoc/>
    public override DocumentMode Modes => DocumentMode.All;

    /// <inheritdoc/>
    public override IReadOnlyList<BlockField> Fields =>
    [
        BlockField.Text("text", PageKrafterStrings.Fields.Text, PageKrafterText.Get(PageKrafterStrings.Samples.YourHeading)) with { HelpText = PageKrafterStrings.Fields.HeadingHelp, AcceptsTokens = true },
        BlockField.Select("level", PageKrafterStrings.Fields.Level, "h2", ("h1", PageKrafterStrings.Fields.H1), ("h2", PageKrafterStrings.Fields.H2), ("h3", PageKrafterStrings.Fields.H3), ("h4", PageKrafterStrings.Fields.H4), ("h5", PageKrafterStrings.Fields.H5), ("h6", PageKrafterStrings.Fields.H6)),
    ];

    /// <inheritdoc/>
    public override string Summarize(BlockNode node) => Html.Truncate(node.Get("text") ?? string.Empty, 32);

    /// <inheritdoc/>
    public override ValueTask<string> RenderAsync(BlockRenderContext context)
    {
        string level = context.Value("level") is "h1" or "h2" or "h3" or "h4" or "h5" or "h6" ? context.Value("level") : "h2";
        if (context.IsEmail)
        {
            string size = level switch
            {
                "h1" => "30px",
                "h2" => "24px",
                "h3" => "20px",
                "h4" => "18px",
                "h5" => "16px",
                _ => "14px",
            };

            return ValueTask.FromResult($"""<{level} class="pk-heading" style="margin:0 0 12px;font-size:{size};line-height:1.25;font-weight:bold"{context.EditableAttributes("text")}>{context.Text("text")}</{level}>""");
        }

        return ValueTask.FromResult($"""<{level} class="pk-heading"{context.EditableAttributes("text")}>{context.Text("text")}</{level}>""");
    }
}