namespace PageKrafter.Blocks.BuiltIn;

/// <summary>A link drawn as a button, for web pages and emails.</summary>
public sealed class ButtonBlock : BlockDefinition
{
    /// <inheritdoc/>
    public override string Type => BlockTypes.Button;

    /// <inheritdoc/>
    public override string Label => PageKrafterStrings.Blocks.Button;

    /// <inheritdoc/>
    public override string Icon => BlockIcons.Button;

    /// <inheritdoc/>
    public override int Order => 2;

    /// <inheritdoc/>
    public override DocumentMode Modes => DocumentMode.All;

    /// <inheritdoc/>
    public override IReadOnlyList<BlockField> Fields =>
    [
        BlockField.Text("text", PageKrafterStrings.Fields.Text, PageKrafterText.Get(PageKrafterStrings.Samples.LearnMore)),
        BlockField.Url("url", PageKrafterStrings.Fields.Link, "#"),
        BlockField.Checkbox("newTab", PageKrafterStrings.Fields.NewTab),
        BlockField.Select("size", PageKrafterStrings.Fields.Size, "md", ("sm", PageKrafterStrings.Fields.Small), ("md", PageKrafterStrings.Fields.Medium), ("lg", PageKrafterStrings.Fields.Large)),
        BlockField.Checkbox("fullWidth", PageKrafterStrings.Fields.FullWidth),
        BlockField.Color("buttonColor", PageKrafterStrings.Fields.ButtonColor, "#2563eb"),
        BlockField.Color("buttonTextColor", PageKrafterStrings.Fields.ButtonTextColor, "#ffffff"),
        BlockField.Text("buttonRadius", PageKrafterStrings.Fields.ButtonRadius, "6px", FieldGroups.Style),
    ];

    /// <inheritdoc/>
    public override string Summarize(BlockNode node) => Html.Truncate(node.Get("text") ?? string.Empty, 32);

    /// <inheritdoc/>
    public override ValueTask<string> RenderAsync(BlockRenderContext context)
    {
        string href = Html.Encode(Html.SafeUrl(context.Value("url")) is { Length: > 0 } url ? url : "#");
        string target = context.Bool("newTab") ? " target=\"_blank\" rel=\"noopener\"" : string.Empty;
        string background = context.Style("buttonColor");
        string color = context.Style("buttonTextColor");
        string radius = context.Style("buttonRadius");
        (string padding, string fontSize) = context.Value("size") switch
        {
            "sm" => ("8px 14px", "14px"),
            "lg" => ("16px 30px", "18px"),
            _ => ("12px 22px", "16px"),
        };

        bool fullWidth = context.Bool("fullWidth");
        string editable = context.EditableAttributes("text");

        if (context.IsEmail)
        {
            string align = context.Node.Get(CommonStyles.Align) is "left" or "right" ? context.Node.Get(CommonStyles.Align)! : "center";
            string link = Css.Declarations(
                ("display", "block"),
                ("padding", padding),
                ("color", color),
                ("font-size", fontSize),
                ("font-weight", "bold"),
                ("text-decoration", "none"),
                ("border-radius", radius));

            string tableWidth = fullWidth ? " width=\"100%\"" : string.Empty;
            return ValueTask.FromResult(
                $"""<div class="pk-button"><table role="presentation" cellpadding="0" cellspacing="0" border="0" align="{align}"{tableWidth}><tr><td align="center" bgcolor="{Html.Encode(background)}" style="{Html.Encode(Css.Declarations(("border-radius", radius), ("background-color", background)))}"><a href="{href}"{target} style="{Html.Encode(link)}"{editable}>{context.Text("text")}</a></td></tr></table></div>""");
        }

        string style = Css.Declarations(
            ("background-color", background),
            ("color", color),
            ("padding", padding),
            ("font-size", fontSize),
            ("border-radius", radius),
            ("display", fullWidth ? "block" : string.Empty),
            ("text-align", fullWidth ? "center" : string.Empty));

        return ValueTask.FromResult($"""<div class="pk-button"><a class="pk-btn" href="{href}"{target} style="{Html.Encode(style)}"{editable}>{context.Text("text")}</a></div>""");
    }
}