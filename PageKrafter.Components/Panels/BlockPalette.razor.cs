using System.Text.Json;
using Microsoft.AspNetCore.Components.Web;

namespace PageKrafter.Components.Panels;

/// <summary>The blocks that can be added to the current document. Clicking one inserts it near the selection, and dragging one drops it on the canvas.</summary>
public partial class BlockPalette
{
    private string search = string.Empty;

    /// <summary>The editor that receives the inserted block.</summary>
    [Parameter, EditorRequired]
    public PageKrafterEditor Editor { get; set; } = default!;

    private IReadOnlyList<IGrouping<string, BlockDefinition>> Groups => Editor.Blocks
        .PaletteFor(Editor.Session.Document.Mode)
        .Where(Editor.Session.IsAllowed)
        .Where(Matches)
        .GroupBy(block => block.Category)
        .ToArray();

    private bool Matches(BlockDefinition block)
    {
        string term = search.Trim();
        return term.Length == 0
            || Editor.Text(block.Label).Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || Editor.CategoryName(block.Category).Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || Editor.Text(block.Description).Contains(term, StringComparison.CurrentCultureIgnoreCase);
    }

    private static string Payload(BlockDefinition block) => JsonSerializer.Serialize(new { kind = "block", blockType = block.Type });

    private string Tooltip(BlockDefinition block)
    {
        string description = Editor.Text(block.Description);
        return description.Length > 0 ? description : Editor.Text(block.Label);
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs args, BlockDefinition block)
    {
        if (args.Key is "Enter" or " ")
        {
            await Editor.InsertBlockAsync(block.Type);
        }
    }
}