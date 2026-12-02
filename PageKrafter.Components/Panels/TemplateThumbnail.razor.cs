namespace PageKrafter.Components.Panels;

/// <summary>A schematic drawn from the template's block tree, so saved templates get a preview without screenshots.</summary>
public partial class TemplateThumbnail
{
    /// <summary>The template to draw. A page template draws its top-level blocks. A section template draws the section itself.</summary>
    [Parameter, EditorRequired]
    public PageTemplate Template { get; set; } = default!;

    /// <summary>The editor, used to translate the blank label.</summary>
    [Parameter, EditorRequired]
    public PageKrafterEditor Editor { get; set; } = default!;

    private IReadOnlyList<BlockNode> Rows => Template.Kind == TemplateKind.Page
        ? Template.Content.ChildrenOf(SlotDefinition.Default)
        : [Template.Content];
}