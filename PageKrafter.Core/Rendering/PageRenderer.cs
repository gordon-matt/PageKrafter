namespace PageKrafter.Rendering;

/// <summary>
/// Turns a document into HTML. An unknown block, or a block that does not include the document mode, is omitted from exported HTML and shown as a placeholder in the editor.
/// A block that throws is a placeholder in the editor. Cancellation is not caught. Nesting deeper than 48 levels renders nothing.
/// Common styles and editor attributes are written onto the block's first element. Editor HTML that does not start with an element is wrapped in a <c>div</c>.
/// </summary>
public sealed class PageRenderer(BlockRegistry registry, IHtmlContentSanitizer sanitizer, IServiceProvider services)
{
    private const int MaxDepth = 48;

    /// <summary>Renders the page body. Store this in a CMS field, or render it in a host page. A null <paramref name="options"/> uses <see cref="RenderOptions.Export"/>.</summary>
    /// <param name="document">The document.</param>
    /// <param name="options">Export or editor options. <see langword="null"/> means export.</param>
    /// <param name="cancellationToken">Cancels rendering. A cancelled block is not turned into a placeholder.</param>
    /// <returns>The body HTML.</returns>
    public async Task<string> RenderAsync(PageDocument document, RenderOptions? options = null, CancellationToken cancellationToken = default)
    {
        options ??= RenderOptions.Export;
        string body = await RenderNodeAsync(document.Root, document, options, 0, cancellationToken);
        return options.IncludeBaseStyles ? $"<style>{BaseStyles.For(document.Mode)}</style>{body}" : body;
    }

    /// <summary>
    /// Renders a complete HTML document, which is what an email send or a standalone page needs.
    /// Base styles go in the head, the title is encoded, and an email adds the compatibility meta tags.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="title">The document title. The default is empty.</param>
    /// <param name="cancellationToken">Cancels rendering.</param>
    /// <returns>The document, including the doctype.</returns>
    public async Task<string> RenderDocumentAsync(PageDocument document, string title = "", CancellationToken cancellationToken = default)
    {
        string body = await RenderAsync(document, RenderOptions.Export with { IncludeBaseStyles = false }, cancellationToken);
        string head = document.Mode == DocumentMode.Email
            ? """<meta http-equiv="X-UA-Compatible" content="IE=edge"><meta name="x-apple-disable-message-reformatting"><meta name="format-detection" content="telephone=no,address=no,email=no,date=no">"""
            : string.Empty;

        return $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            {head}<title>{Html.Encode(title)}</title>
            <style>{BaseStyles.For(document.Mode)}</style>
            </head>
            <body style="margin:0;padding:0;">
            {body}
            </body>
            </html>
            """;
    }

    internal async Task<string> RenderNodeAsync(BlockNode node, PageDocument document, RenderOptions options, int depth, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        bool editor = options.Purpose == RenderPurpose.Editor;
        if (depth > MaxDepth)
        {
            return string.Empty;
        }

        var definition = registry.Find(node.Type);
        if (definition is null)
        {
            return editor ? Placeholder(node, node.Type, PageKrafterText.Get(PageKrafterStrings.Chrome.UnknownKept, node.Type)) : string.Empty;
        }

        if (!definition.Modes.HasFlag(document.Mode))
        {
            string name = Show(definition.Label);
            string message = PageKrafterText.Get(
                document.Mode == DocumentMode.Email ? PageKrafterStrings.Chrome.NotInEmail : PageKrafterStrings.Chrome.NotInWeb,
                name);
            return editor ? Placeholder(node, name, message) : string.Empty;
        }

        var context = new BlockRenderContext(this, node, definition, document, options, depth, services, sanitizer, cancellationToken);
        string html;
        try
        {
            html = await definition.RenderAsync(context);
        }
        catch (Exception ex) when (editor && ex is not OperationCanceledException)
        {
            string failed = Show(definition.Label);
            return Placeholder(node, failed, PageKrafterText.Get(PageKrafterStrings.Chrome.CouldNotShow, failed, ex.Message));
        }

        var styles = definition.UsesCommonStyles
            ? CommonStyles.Resolve(node, document.Mode, definition.SelfAppliedStyles(document.Mode))
            : default;

        var attributes = new List<(string Name, string Value)>();
        if (!string.IsNullOrEmpty(styles.Id))
        {
            attributes.Add(("id", styles.Id));
        }

        if (editor)
        {
            string label = Show(definition.Label);
            attributes.AddRange(EditorAttributes(node, label));
            if (ReferenceEquals(node, document.Root))
            {
                attributes.Add(("data-pk-root", string.Empty));
            }

            if (string.IsNullOrWhiteSpace(html))
            {
                return Placeholder(node, label, label, "pk-empty-block");
            }
        }

        string cssClass = styles.CssClass ?? string.Empty;
        string style = styles.Style ?? string.Empty;
        if (cssClass.Length == 0 && style.Length == 0 && attributes.Count == 0)
        {
            return html;
        }

        string? rewritten = StartTagRewriter.Apply(html, cssClass, style, attributes);
        return rewritten is not null
            ? rewritten
            : editor ? StartTagRewriter.Apply($"<div class=\"pk-wrap\">{html}</div>", cssClass, style, attributes)! : html;
    }

    private static string Show(string value) =>
        value.StartsWith(PageKrafterStrings.Prefix, StringComparison.Ordinal) ? PageKrafterText.Get(value) : value;

    private static IEnumerable<(string Name, string Value)> EditorAttributes(BlockNode node, string label) =>
    [
        ("data-pk-id", node.Id),
        ("data-pk-type", node.Type),
        ("data-pk-label", label),
    ];

    private static string Placeholder(BlockNode node, string label, string message, string cssClass = "pk-missing") =>
        $"<div class=\"{cssClass}\" data-pk-id=\"{Html.Encode(node.Id)}\" data-pk-type=\"{Html.Encode(node.Type)}\" data-pk-label=\"{Html.Encode(label)}\">{Html.Encode(message)}</div>";
}