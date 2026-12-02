namespace PageKrafter.Localization;

/// <summary>Catalog keys for the text PageKrafter shows. The values are keys, not English.</summary>
public static class PageKrafterStrings
{
    /// <summary>The prefix on every key, including the slash.</summary>
    public const string Prefix = "PageKrafter/";

    /// <summary>Keys for this part of the editor.</summary>
    public static class Chrome
    {
        /// <summary>The undo button. Catalog key <c>PageKrafter/Chrome.Undo</c>.</summary>
        public const string Undo = Prefix + "Chrome.Undo";

        /// <summary>The redo button. Catalog key <c>PageKrafter/Chrome.Redo</c>.</summary>
        public const string Redo = Prefix + "Chrome.Redo";

        /// <summary>The undo button tooltip. Catalog key <c>PageKrafter/Chrome.UndoTip</c>.</summary>
        public const string UndoTip = Prefix + "Chrome.UndoTip";

        /// <summary>The redo button tooltip. Catalog key <c>PageKrafter/Chrome.RedoTip</c>.</summary>
        public const string RedoTip = Prefix + "Chrome.RedoTip";

        /// <summary>The mode label for an email. Catalog key <c>PageKrafter/Chrome.Email</c>.</summary>
        public const string Email = Prefix + "Chrome.Email";

        /// <summary>The mode label for a web page. Catalog key <c>PageKrafter/Chrome.WebPage</c>.</summary>
        public const string WebPage = Prefix + "Chrome.WebPage";

        /// <summary>The label for the preview-width buttons. Catalog key <c>PageKrafter/Chrome.PreviewSize</c>.</summary>
        public const string PreviewSize = Prefix + "Chrome.PreviewSize";

        /// <summary>The desktop preview width. Catalog key <c>PageKrafter/Chrome.Desktop</c>.</summary>
        public const string Desktop = Prefix + "Chrome.Desktop";

        /// <summary>The tablet preview width. Catalog key <c>PageKrafter/Chrome.Tablet</c>.</summary>
        public const string Tablet = Prefix + "Chrome.Tablet";

        /// <summary>The mobile preview width. Catalog key <c>PageKrafter/Chrome.Mobile</c>.</summary>
        public const string Mobile = Prefix + "Chrome.Mobile";

        /// <summary>The button that returns to editing. Catalog key <c>PageKrafter/Chrome.Edit</c>.</summary>
        public const string Edit = Prefix + "Chrome.Edit";

        /// <summary>The button that shows the finished page. Catalog key <c>PageKrafter/Chrome.Preview</c>.</summary>
        public const string Preview = Prefix + "Chrome.Preview";

        /// <summary>The button that saves the page. Catalog key <c>PageKrafter/Chrome.Save</c>.</summary>
        public const string Save = Prefix + "Chrome.Save";

        /// <summary>The save button while a save is in progress. Catalog key <c>PageKrafter/Chrome.Saving</c>.</summary>
        public const string Saving = Prefix + "Chrome.Saving";

        /// <summary>The accessible name of the side panel. Catalog key <c>PageKrafter/Chrome.Sidebar</c>.</summary>
        public const string Sidebar = Prefix + "Chrome.Sidebar";

        /// <summary>The blocks tab. Catalog key <c>PageKrafter/Chrome.Blocks</c>.</summary>
        public const string Blocks = Prefix + "Chrome.Blocks";

        /// <summary>The templates tab. Catalog key <c>PageKrafter/Chrome.Templates</c>.</summary>
        public const string Templates = Prefix + "Chrome.Templates";

        /// <summary>The layers tab. Catalog key <c>PageKrafter/Chrome.Layers</c>.</summary>
        public const string Layers = Prefix + "Chrome.Layers";

        /// <summary>The accessible name of the page canvas. Catalog key <c>PageKrafter/Chrome.Canvas</c>.</summary>
        public const string Canvas = Prefix + "Chrome.Canvas";

        /// <summary>The accessible name of the settings panel. Catalog key <c>PageKrafter/Chrome.Settings</c>.</summary>
        public const string Settings = Prefix + "Chrome.Settings";

        /// <summary>The placeholder of the block search box. Catalog key <c>PageKrafter/Chrome.SearchBlocks</c>.</summary>
        public const string SearchBlocks = Prefix + "Chrome.SearchBlocks";

        /// <summary>Shown when the block search has no matches. {0} is the search text. Catalog key <c>PageKrafter/Chrome.NoBlocks</c>.</summary>
        public const string NoBlocks = Prefix + "Chrome.NoBlocks";

        /// <summary>The hint under the block search. Catalog key <c>PageKrafter/Chrome.PaletteHint</c>.</summary>
        public const string PaletteHint = Prefix + "Chrome.PaletteHint";

        /// <summary>Shown when no block is selected. Catalog key <c>PageKrafter/Chrome.SelectBlock</c>.</summary>
        public const string SelectBlock = Prefix + "Chrome.SelectBlock";

        /// <summary>The heading for the page block's settings. Catalog key <c>PageKrafter/Chrome.PageSettings</c>.</summary>
        public const string PageSettings = Prefix + "Chrome.PageSettings";

        /// <summary>The accessible name of the block action buttons. Catalog key <c>PageKrafter/Chrome.BlockActions</c>.</summary>
        public const string BlockActions = Prefix + "Chrome.BlockActions";

        /// <summary>The button that selects the containing block. Catalog key <c>PageKrafter/Chrome.SelectParent</c>.</summary>
        public const string SelectParent = Prefix + "Chrome.SelectParent";

        /// <summary>The tooltip for selecting the containing block. Catalog key <c>PageKrafter/Chrome.SelectParentTip</c>.</summary>
        public const string SelectParentTip = Prefix + "Chrome.SelectParentTip";

        /// <summary>The button that moves the block up. Catalog key <c>PageKrafter/Chrome.MoveUp</c>.</summary>
        public const string MoveUp = Prefix + "Chrome.MoveUp";

        /// <summary>The tooltip for moving the block up. Catalog key <c>PageKrafter/Chrome.MoveUpTip</c>.</summary>
        public const string MoveUpTip = Prefix + "Chrome.MoveUpTip";

        /// <summary>The button that moves the block down. Catalog key <c>PageKrafter/Chrome.MoveDown</c>.</summary>
        public const string MoveDown = Prefix + "Chrome.MoveDown";

        /// <summary>The tooltip for moving the block down. Catalog key <c>PageKrafter/Chrome.MoveDownTip</c>.</summary>
        public const string MoveDownTip = Prefix + "Chrome.MoveDownTip";

        /// <summary>The button that copies the block. Catalog key <c>PageKrafter/Chrome.Duplicate</c>.</summary>
        public const string Duplicate = Prefix + "Chrome.Duplicate";

        /// <summary>The tooltip for copying the block. Catalog key <c>PageKrafter/Chrome.DuplicateTip</c>.</summary>
        public const string DuplicateTip = Prefix + "Chrome.DuplicateTip";

        /// <summary>The button that saves the selection as a template. Catalog key <c>PageKrafter/Chrome.SaveAsTemplate</c>.</summary>
        public const string SaveAsTemplate = Prefix + "Chrome.SaveAsTemplate";

        /// <summary>The button that opens the token list. Catalog key <c>PageKrafter/Chrome.InsertToken</c>.</summary>
        public const string InsertToken = Prefix + "Chrome.InsertToken";

        /// <summary>The button that deletes the block. Catalog key <c>PageKrafter/Chrome.Delete</c>.</summary>
        public const string Delete = Prefix + "Chrome.Delete";

        /// <summary>The tooltip for deleting the block. Catalog key <c>PageKrafter/Chrome.DeleteTip</c>.</summary>
        public const string DeleteTip = Prefix + "Chrome.DeleteTip";

        /// <summary>The heading of the token list. Catalog key <c>PageKrafter/Chrome.Tokens</c>.</summary>
        public const string Tokens = Prefix + "Chrome.Tokens";

        /// <summary>The hint under the token list. Catalog key <c>PageKrafter/Chrome.InsertAtCursor</c>.</summary>
        public const string InsertAtCursor = Prefix + "Chrome.InsertAtCursor";

        /// <summary>Shown for a block the editor does not know. Catalog key <c>PageKrafter/Chrome.UnknownBlock</c>.</summary>
        public const string UnknownBlock = Prefix + "Chrome.UnknownBlock";

        /// <summary>The accessible name of a colour picker. {0} is the field name. Catalog key <c>PageKrafter/Chrome.PickColor</c>.</summary>
        public const string PickColor = Prefix + "Chrome.PickColor";

        /// <summary>The option that clears a colour. Catalog key <c>PageKrafter/Chrome.None</c>.</summary>
        public const string None = Prefix + "Chrome.None";

        /// <summary>The button that clears a colour. Catalog key <c>PageKrafter/Chrome.Clear</c>.</summary>
        public const string Clear = Prefix + "Chrome.Clear";

        /// <summary>The accessible name of a colour clear button. {0} is the field name. Catalog key <c>PageKrafter/Chrome.ClearField</c>.</summary>
        public const string ClearField = Prefix + "Chrome.ClearField";

        /// <summary>The button that opens the rich text editor. Catalog key <c>PageKrafter/Chrome.EditRichText</c>.</summary>
        public const string EditRichText = Prefix + "Chrome.EditRichText";

        /// <summary>The accessible name of the rich text button. {0} is the field name. Catalog key <c>PageKrafter/Chrome.EditRichTextField</c>.</summary>
        public const string EditRichTextField = Prefix + "Chrome.EditRichTextField";

        /// <summary>The button that opens the file picker. Catalog key <c>PageKrafter/Chrome.BrowseFiles</c>.</summary>
        public const string BrowseFiles = Prefix + "Chrome.BrowseFiles";

        /// <summary>The accessible name of the file picker button. {0} is the field name. Catalog key <c>PageKrafter/Chrome.BrowseFilesFor</c>.</summary>
        public const string BrowseFilesFor = Prefix + "Chrome.BrowseFilesFor";

        /// <summary>The button that closes a dialog. Catalog key <c>PageKrafter/Chrome.Close</c>.</summary>
        public const string Close = Prefix + "Chrome.Close";

        /// <summary>The button that closes the rich text dialog. Catalog key <c>PageKrafter/Chrome.Done</c>.</summary>
        public const string Done = Prefix + "Chrome.Done";

        /// <summary>The title of the rich text dialog. Catalog key <c>PageKrafter/Chrome.EditText</c>.</summary>
        public const string EditText = Prefix + "Chrome.EditText";

        /// <summary>The title of the rich text dialog. {0} is the field name. Catalog key <c>PageKrafter/Chrome.EditField</c>.</summary>
        public const string EditField = Prefix + "Chrome.EditField";

        /// <summary>The title of the HTML dialog. Catalog key <c>PageKrafter/Chrome.ExportedHtml</c>.</summary>
        public const string ExportedHtml = Prefix + "Chrome.ExportedHtml";

        /// <summary>The hint in the HTML dialog. Catalog key <c>PageKrafter/Chrome.ExportHint</c>.</summary>
        public const string ExportHint = Prefix + "Chrome.ExportHint";

        /// <summary>The button that copies the HTML. Catalog key <c>PageKrafter/Chrome.Copy</c>.</summary>
        public const string Copy = Prefix + "Chrome.Copy";

        /// <summary>The button that shows the generated HTML. Catalog key <c>PageKrafter/Chrome.Html</c>.</summary>
        public const string Html = Prefix + "Chrome.Html";

        /// <summary>The toast shown after the HTML is copied. Catalog key <c>PageKrafter/Chrome.Copied</c>.</summary>
        public const string Copied = Prefix + "Chrome.Copied";

        /// <summary>The title when saving a whole page. Catalog key <c>PageKrafter/Chrome.SavePageTemplate</c>.</summary>
        public const string SavePageTemplate = Prefix + "Chrome.SavePageTemplate";

        /// <summary>The title when saving a block. Catalog key <c>PageKrafter/Chrome.SaveBlockTemplate</c>.</summary>
        public const string SaveBlockTemplate = Prefix + "Chrome.SaveBlockTemplate";

        /// <summary>The hint when saving a whole page. Catalog key <c>PageKrafter/Chrome.SavePageHint</c>.</summary>
        public const string SavePageHint = Prefix + "Chrome.SavePageHint";

        /// <summary>The hint when saving a block. Catalog key <c>PageKrafter/Chrome.SaveBlockHint</c>.</summary>
        public const string SaveBlockHint = Prefix + "Chrome.SaveBlockHint";

        /// <summary>The template name field. Catalog key <c>PageKrafter/Chrome.Name</c>.</summary>
        public const string Name = Prefix + "Chrome.Name";

        /// <summary>The template category field. Catalog key <c>PageKrafter/Chrome.Category</c>.</summary>
        public const string Category = Prefix + "Chrome.Category";

        /// <summary>The template description field. Catalog key <c>PageKrafter/Chrome.Description</c>.</summary>
        public const string Description = Prefix + "Chrome.Description";

        /// <summary>The button that closes the save dialog without saving. Catalog key <c>PageKrafter/Chrome.Cancel</c>.</summary>
        public const string Cancel = Prefix + "Chrome.Cancel";

        /// <summary>The button that saves the template. Catalog key <c>PageKrafter/Chrome.SaveTemplate</c>.</summary>
        public const string SaveTemplate = Prefix + "Chrome.SaveTemplate";

        /// <summary>The heading for section templates. Catalog key <c>PageKrafter/Chrome.Sections</c>.</summary>
        public const string Sections = Prefix + "Chrome.Sections";

        /// <summary>The hint under section templates. Catalog key <c>PageKrafter/Chrome.SectionHint</c>.</summary>
        public const string SectionHint = Prefix + "Chrome.SectionHint";

        /// <summary>The text before the save-as-template button name. Catalog key <c>PageKrafter/Chrome.SaveOwnBefore</c>.</summary>
        public const string SaveOwnBefore = Prefix + "Chrome.SaveOwnBefore";

        /// <summary>The heading for page templates. Catalog key <c>PageKrafter/Chrome.Pages</c>.</summary>
        public const string Pages = Prefix + "Chrome.Pages";

        /// <summary>The hint under page templates. Catalog key <c>PageKrafter/Chrome.PageHint</c>.</summary>
        public const string PageHint = Prefix + "Chrome.PageHint";

        /// <summary>The button that saves the open page as a template. Catalog key <c>PageKrafter/Chrome.SaveThisPage</c>.</summary>
        public const string SaveThisPage = Prefix + "Chrome.SaveThisPage";

        /// <summary>The accessible name of a template's delete button. Catalog key <c>PageKrafter/Chrome.DeleteTemplate</c>.</summary>
        public const string DeleteTemplate = Prefix + "Chrome.DeleteTemplate";

        /// <summary>The accessible name of a named template's delete button. {0} is the template name. Catalog key <c>PageKrafter/Chrome.DeleteNamed</c>.</summary>
        public const string DeleteNamed = Prefix + "Chrome.DeleteNamed";

        /// <summary>The thumbnail label for a template with no preview. Catalog key <c>PageKrafter/Chrome.Blank</c>.</summary>
        public const string Blank = Prefix + "Chrome.Blank";

        /// <summary>The accessible name of the layer tree. Catalog key <c>PageKrafter/Chrome.LayersLabel</c>.</summary>
        public const string LayersLabel = Prefix + "Chrome.LayersLabel";

        /// <summary>The hint above the layer tree. Catalog key <c>PageKrafter/Chrome.LayersHint</c>.</summary>
        public const string LayersHint = Prefix + "Chrome.LayersHint";

        /// <summary>The button that collapses a layer. Catalog key <c>PageKrafter/Chrome.Collapse</c>.</summary>
        public const string Collapse = Prefix + "Chrome.Collapse";

        /// <summary>The button that expands a layer. Catalog key <c>PageKrafter/Chrome.Expand</c>.</summary>
        public const string Expand = Prefix + "Chrome.Expand";

        /// <summary>The confirmation before a page template replaces the page. {0} is the template name. Catalog key <c>PageKrafter/Chrome.ReplacePage</c>.</summary>
        public const string ReplacePage = Prefix + "Chrome.ReplacePage";

        /// <summary>The toast after a template is saved. {0} is the template name. Catalog key <c>PageKrafter/Chrome.SavedTemplate</c>.</summary>
        public const string SavedTemplate = Prefix + "Chrome.SavedTemplate";

        /// <summary>The confirmation before a template is deleted. {0} is the template name. Catalog key <c>PageKrafter/Chrome.DeleteTemplateConfirm</c>.</summary>
        public const string DeleteTemplateConfirm = Prefix + "Chrome.DeleteTemplateConfirm";

        /// <summary>Shown when a token is chosen with no text field focused. Catalog key <c>PageKrafter/Chrome.TokenFirst</c>.</summary>
        public const string TokenFirst = Prefix + "Chrome.TokenFirst";

        /// <summary>The toast when the saved page cannot be opened. Catalog key <c>PageKrafter/Chrome.PageUnreadable</c>.</summary>
        public const string PageUnreadable = Prefix + "Chrome.PageUnreadable";

        /// <summary>Shown when a drop carries no block. Catalog key <c>PageKrafter/Chrome.NothingToDrop</c>.</summary>
        public const string NothingToDrop = Prefix + "Chrome.NothingToDrop";

        /// <summary>Shown on the canvas when rendering fails. {0} is the error detail. Catalog key <c>PageKrafter/Chrome.PageFailed</c>.</summary>
        public const string PageFailed = Prefix + "Chrome.PageFailed";

        /// <summary>Shown in the editor when a video has no link. Catalog key <c>PageKrafter/Chrome.VideoMissing</c>.</summary>
        public const string VideoMissing = Prefix + "Chrome.VideoMissing";

        /// <summary>The title of a video frame. Catalog key <c>PageKrafter/Chrome.VideoTitle</c>.</summary>
        public const string VideoTitle = Prefix + "Chrome.VideoTitle";

        /// <summary>The empty-slot hint in the editor. {0} is the slot, such as this box or a column. Catalog key <c>PageKrafter/Chrome.DropInto</c>.</summary>
        public const string DropInto = Prefix + "Chrome.DropInto";

        /// <summary>Shown in the editor for a block type that is not registered. {0} is the type id. Catalog key <c>PageKrafter/Chrome.UnknownKept</c>.</summary>
        public const string UnknownKept = Prefix + "Chrome.UnknownKept";

        /// <summary>Shown when a block cannot be used in an email. {0} is the block name. Catalog key <c>PageKrafter/Chrome.NotInEmail</c>.</summary>
        public const string NotInEmail = Prefix + "Chrome.NotInEmail";

        /// <summary>Shown when a block cannot be used on a web page. {0} is the block name. Catalog key <c>PageKrafter/Chrome.NotInWeb</c>.</summary>
        public const string NotInWeb = Prefix + "Chrome.NotInWeb";

        /// <summary>Shown when a block fails to render in the editor. {0} is the block name and {1} is the error detail. Catalog key <c>PageKrafter/Chrome.CouldNotShow</c>.</summary>
        public const string CouldNotShow = Prefix + "Chrome.CouldNotShow";

        /// <summary>The canvas button that drags the selected block. Catalog key <c>PageKrafter/Chrome.DragToMove</c>.</summary>
        public const string DragToMove = Prefix + "Chrome.DragToMove";

        /// <summary>The rich-text button for bold. Catalog key <c>PageKrafter/Chrome.Bold</c>.</summary>
        public const string Bold = Prefix + "Chrome.Bold";

        /// <summary>The rich-text button for italic. Catalog key <c>PageKrafter/Chrome.Italic</c>.</summary>
        public const string Italic = Prefix + "Chrome.Italic";

        /// <summary>The rich-text button for underline. Catalog key <c>PageKrafter/Chrome.Underline</c>.</summary>
        public const string Underline = Prefix + "Chrome.Underline";

        /// <summary>The rich-text button that adds a link. Catalog key <c>PageKrafter/Chrome.MakeLink</c>.</summary>
        public const string MakeLink = Prefix + "Chrome.MakeLink";

        /// <summary>The rich-text button that removes a link. Catalog key <c>PageKrafter/Chrome.RemoveLink</c>.</summary>
        public const string RemoveLink = Prefix + "Chrome.RemoveLink";

        /// <summary>The rich-text button for a bulleted list. Catalog key <c>PageKrafter/Chrome.BulletList</c>.</summary>
        public const string BulletList = Prefix + "Chrome.BulletList";

        /// <summary>The rich-text button for a numbered list. Catalog key <c>PageKrafter/Chrome.NumberedList</c>.</summary>
        public const string NumberedList = Prefix + "Chrome.NumberedList";

        /// <summary>The rich-text button that removes formatting. Catalog key <c>PageKrafter/Chrome.ClearFormatting</c>.</summary>
        public const string ClearFormatting = Prefix + "Chrome.ClearFormatting";

        /// <summary>The prompt that asks for a link address. Catalog key <c>PageKrafter/Chrome.LinkAddress</c>.</summary>
        public const string LinkAddress = Prefix + "Chrome.LinkAddress";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class Groups
    {
        /// <summary>The content group in the settings panel. Catalog key <c>PageKrafter/Groups.Content</c>.</summary>
        public const string Content = Prefix + "Groups.Content";

        /// <summary>The style group in the settings panel. Catalog key <c>PageKrafter/Groups.Style</c>.</summary>
        public const string Style = Prefix + "Groups.Style";

        /// <summary>The advanced group in the settings panel. Catalog key <c>PageKrafter/Groups.Advanced</c>.</summary>
        public const string Advanced = Prefix + "Groups.Advanced";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class Categories
    {
        /// <summary>The layout block category. Catalog key <c>PageKrafter/Categories.Layout</c>.</summary>
        public const string Layout = Prefix + "Categories.Layout";

        /// <summary>The basic block category. Catalog key <c>PageKrafter/Categories.Basic</c>.</summary>
        public const string Basic = Prefix + "Categories.Basic";

        /// <summary>The media block category. Catalog key <c>PageKrafter/Categories.Media</c>.</summary>
        public const string Media = Prefix + "Categories.Media";

        /// <summary>The advanced block category. Catalog key <c>PageKrafter/Categories.Advanced</c>.</summary>
        public const string Advanced = Prefix + "Categories.Advanced";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class TemplateCats
    {
        /// <summary>The built-in layout template category. Catalog key <c>PageKrafter/TemplateCats.Layouts</c>.</summary>
        public const string Layouts = Prefix + "TemplateCats.Layouts";

        /// <summary>The built-in content template category. Catalog key <c>PageKrafter/TemplateCats.Content</c>.</summary>
        public const string Content = Prefix + "TemplateCats.Content";

        /// <summary>The built-in page template category. Catalog key <c>PageKrafter/TemplateCats.StarterPages</c>.</summary>
        public const string StarterPages = Prefix + "TemplateCats.StarterPages";

        /// <summary>The category for templates the editor saved. Catalog key <c>PageKrafter/TemplateCats.MyTemplates</c>.</summary>
        public const string MyTemplates = Prefix + "TemplateCats.MyTemplates";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class Blocks
    {
        /// <summary>The page block. Catalog key <c>PageKrafter/Blocks.Page</c>.</summary>
        public const string Page = Prefix + "Blocks.Page";

        /// <summary>The section block. Catalog key <c>PageKrafter/Blocks.Section</c>.</summary>
        public const string Section = Prefix + "Blocks.Section";

        /// <summary>The section block description. Catalog key <c>PageKrafter/Blocks.SectionDescription</c>.</summary>
        public const string SectionDescription = Prefix + "Blocks.SectionDescription";

        /// <summary>The columns block. Catalog key <c>PageKrafter/Blocks.Columns</c>.</summary>
        public const string Columns = Prefix + "Blocks.Columns";

        /// <summary>The columns block description. Catalog key <c>PageKrafter/Blocks.ColumnsDescription</c>.</summary>
        public const string ColumnsDescription = Prefix + "Blocks.ColumnsDescription";

        /// <summary>The box block. Catalog key <c>PageKrafter/Blocks.Box</c>.</summary>
        public const string Box = Prefix + "Blocks.Box";

        /// <summary>The box block description. Catalog key <c>PageKrafter/Blocks.BoxDescription</c>.</summary>
        public const string BoxDescription = Prefix + "Blocks.BoxDescription";

        /// <summary>The heading block. Catalog key <c>PageKrafter/Blocks.Heading</c>.</summary>
        public const string Heading = Prefix + "Blocks.Heading";

        /// <summary>The text block. Catalog key <c>PageKrafter/Blocks.Text</c>.</summary>
        public const string Text = Prefix + "Blocks.Text";

        /// <summary>The button block. Catalog key <c>PageKrafter/Blocks.Button</c>.</summary>
        public const string Button = Prefix + "Blocks.Button";

        /// <summary>The image block. Catalog key <c>PageKrafter/Blocks.Image</c>.</summary>
        public const string Image = Prefix + "Blocks.Image";

        /// <summary>The video block. Catalog key <c>PageKrafter/Blocks.Video</c>.</summary>
        public const string Video = Prefix + "Blocks.Video";

        /// <summary>The divider block. Catalog key <c>PageKrafter/Blocks.Divider</c>.</summary>
        public const string Divider = Prefix + "Blocks.Divider";

        /// <summary>The spacer block. Catalog key <c>PageKrafter/Blocks.Spacer</c>.</summary>
        public const string Spacer = Prefix + "Blocks.Spacer";

        /// <summary>The HTML block. Catalog key <c>PageKrafter/Blocks.Html</c>.</summary>
        public const string Html = Prefix + "Blocks.Html";

        /// <summary>The HTML block description. Catalog key <c>PageKrafter/Blocks.HtmlDescription</c>.</summary>
        public const string HtmlDescription = Prefix + "Blocks.HtmlDescription";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class Fields
    {
        /// <summary>The padding field. Catalog key <c>PageKrafter/Fields.Padding</c>.</summary>
        public const string Padding = Prefix + "Fields.Padding";

        /// <summary>The padding example. Catalog key <c>PageKrafter/Fields.PaddingHint</c>.</summary>
        public const string PaddingHint = Prefix + "Fields.PaddingHint";

        /// <summary>The margin field. Catalog key <c>PageKrafter/Fields.Margin</c>.</summary>
        public const string Margin = Prefix + "Fields.Margin";

        /// <summary>The margin example. Catalog key <c>PageKrafter/Fields.MarginHint</c>.</summary>
        public const string MarginHint = Prefix + "Fields.MarginHint";

        /// <summary>The background colour field. Catalog key <c>PageKrafter/Fields.Background</c>.</summary>
        public const string Background = Prefix + "Fields.Background";

        /// <summary>The text colour field. Catalog key <c>PageKrafter/Fields.TextColor</c>.</summary>
        public const string TextColor = Prefix + "Fields.TextColor";

        /// <summary>The text alignment field. Catalog key <c>PageKrafter/Fields.Alignment</c>.</summary>
        public const string Alignment = Prefix + "Fields.Alignment";

        /// <summary>The alignment option that keeps the inherited alignment. Catalog key <c>PageKrafter/Fields.AlignDefault</c>.</summary>
        public const string AlignDefault = Prefix + "Fields.AlignDefault";

        /// <summary>The left alignment. Catalog key <c>PageKrafter/Fields.Left</c>.</summary>
        public const string Left = Prefix + "Fields.Left";

        /// <summary>The centre alignment. Catalog key <c>PageKrafter/Fields.Center</c>.</summary>
        public const string Center = Prefix + "Fields.Center";

        /// <summary>The right alignment. Catalog key <c>PageKrafter/Fields.Right</c>.</summary>
        public const string Right = Prefix + "Fields.Right";

        /// <summary>The justified alignment. Catalog key <c>PageKrafter/Fields.Justify</c>.</summary>
        public const string Justify = Prefix + "Fields.Justify";

        /// <summary>The corner radius field. Catalog key <c>PageKrafter/Fields.Radius</c>.</summary>
        public const string Radius = Prefix + "Fields.Radius";

        /// <summary>The corner radius example. Catalog key <c>PageKrafter/Fields.RadiusHint</c>.</summary>
        public const string RadiusHint = Prefix + "Fields.RadiusHint";

        /// <summary>The CSS class field. Catalog key <c>PageKrafter/Fields.CssClasses</c>.</summary>
        public const string CssClasses = Prefix + "Fields.CssClasses";

        /// <summary>The CSS class help. Catalog key <c>PageKrafter/Fields.CssHelp</c>.</summary>
        public const string CssHelp = Prefix + "Fields.CssHelp";

        /// <summary>The anchor field. Catalog key <c>PageKrafter/Fields.Anchor</c>.</summary>
        public const string Anchor = Prefix + "Fields.Anchor";

        /// <summary>The anchor help. Catalog key <c>PageKrafter/Fields.AnchorHelp</c>.</summary>
        public const string AnchorHelp = Prefix + "Fields.AnchorHelp";

        /// <summary>The visibility field. Catalog key <c>PageKrafter/Fields.Visibility</c>.</summary>
        public const string Visibility = Prefix + "Fields.Visibility";

        /// <summary>The option that shows the block everywhere. Catalog key <c>PageKrafter/Fields.AlwaysVisible</c>.</summary>
        public const string AlwaysVisible = Prefix + "Fields.AlwaysVisible";

        /// <summary>The option that hides the block on phones. Catalog key <c>PageKrafter/Fields.HideMobile</c>.</summary>
        public const string HideMobile = Prefix + "Fields.HideMobile";

        /// <summary>The option that hides the block on desktop. Catalog key <c>PageKrafter/Fields.HideDesktop</c>.</summary>
        public const string HideDesktop = Prefix + "Fields.HideDesktop";

        /// <summary>The text field. Catalog key <c>PageKrafter/Fields.Text</c>.</summary>
        public const string Text = Prefix + "Fields.Text";

        /// <summary>The heading field help. Catalog key <c>PageKrafter/Fields.HeadingHelp</c>.</summary>
        public const string HeadingHelp = Prefix + "Fields.HeadingHelp";

        /// <summary>The heading level field. Catalog key <c>PageKrafter/Fields.Level</c>.</summary>
        public const string Level = Prefix + "Fields.Level";

        /// <summary>The largest heading. Catalog key <c>PageKrafter/Fields.H1</c>.</summary>
        public const string H1 = Prefix + "Fields.H1";

        /// <summary>The second heading level. Catalog key <c>PageKrafter/Fields.H2</c>.</summary>
        public const string H2 = Prefix + "Fields.H2";

        /// <summary>The third heading level. Catalog key <c>PageKrafter/Fields.H3</c>.</summary>
        public const string H3 = Prefix + "Fields.H3";

        /// <summary>The fourth heading level. Catalog key <c>PageKrafter/Fields.H4</c>.</summary>
        public const string H4 = Prefix + "Fields.H4";

        /// <summary>The fifth heading level. Catalog key <c>PageKrafter/Fields.H5</c>.</summary>
        public const string H5 = Prefix + "Fields.H5";

        /// <summary>The smallest heading. Catalog key <c>PageKrafter/Fields.H6</c>.</summary>
        public const string H6 = Prefix + "Fields.H6";

        /// <summary>The text field help. Catalog key <c>PageKrafter/Fields.TextHelp</c>.</summary>
        public const string TextHelp = Prefix + "Fields.TextHelp";

        /// <summary>The link field. Catalog key <c>PageKrafter/Fields.Link</c>.</summary>
        public const string Link = Prefix + "Fields.Link";

        /// <summary>The option that opens a link in a new tab. Catalog key <c>PageKrafter/Fields.NewTab</c>.</summary>
        public const string NewTab = Prefix + "Fields.NewTab";

        /// <summary>The button size field. Catalog key <c>PageKrafter/Fields.Size</c>.</summary>
        public const string Size = Prefix + "Fields.Size";

        /// <summary>The small size. Catalog key <c>PageKrafter/Fields.Small</c>.</summary>
        public const string Small = Prefix + "Fields.Small";

        /// <summary>The medium size. Catalog key <c>PageKrafter/Fields.Medium</c>.</summary>
        public const string Medium = Prefix + "Fields.Medium";

        /// <summary>The large size. Catalog key <c>PageKrafter/Fields.Large</c>.</summary>
        public const string Large = Prefix + "Fields.Large";

        /// <summary>The option that stretches the button. Catalog key <c>PageKrafter/Fields.FullWidth</c>.</summary>
        public const string FullWidth = Prefix + "Fields.FullWidth";

        /// <summary>The button colour field. Catalog key <c>PageKrafter/Fields.ButtonColor</c>.</summary>
        public const string ButtonColor = Prefix + "Fields.ButtonColor";

        /// <summary>The button text colour field. Catalog key <c>PageKrafter/Fields.ButtonTextColor</c>.</summary>
        public const string ButtonTextColor = Prefix + "Fields.ButtonTextColor";

        /// <summary>The button corner radius field. Catalog key <c>PageKrafter/Fields.ButtonRadius</c>.</summary>
        public const string ButtonRadius = Prefix + "Fields.ButtonRadius";

        /// <summary>The image alternative text field. Catalog key <c>PageKrafter/Fields.AltText</c>.</summary>
        public const string AltText = Prefix + "Fields.AltText";

        /// <summary>The alternative text help. Catalog key <c>PageKrafter/Fields.AltHelp</c>.</summary>
        public const string AltHelp = Prefix + "Fields.AltHelp";

        /// <summary>The width field. Catalog key <c>PageKrafter/Fields.Width</c>.</summary>
        public const string Width = Prefix + "Fields.Width";

        /// <summary>The width example. Catalog key <c>PageKrafter/Fields.WidthHint</c>.</summary>
        public const string WidthHint = Prefix + "Fields.WidthHint";

        /// <summary>The option that opens the image link in a new tab. Catalog key <c>PageKrafter/Fields.OpenLinkNewTab</c>.</summary>
        public const string OpenLinkNewTab = Prefix + "Fields.OpenLinkNewTab";

        /// <summary>The caption field. Catalog key <c>PageKrafter/Fields.Caption</c>.</summary>
        public const string Caption = Prefix + "Fields.Caption";

        /// <summary>The image address placeholder. Catalog key <c>PageKrafter/Fields.ImageUrl</c>.</summary>
        public const string ImageUrl = Prefix + "Fields.ImageUrl";

        /// <summary>The video link field. Catalog key <c>PageKrafter/Fields.VideoLink</c>.</summary>
        public const string VideoLink = Prefix + "Fields.VideoLink";

        /// <summary>The video link help. Catalog key <c>PageKrafter/Fields.VideoHelp</c>.</summary>
        public const string VideoHelp = Prefix + "Fields.VideoHelp";

        /// <summary>The aspect ratio field. Catalog key <c>PageKrafter/Fields.Aspect</c>.</summary>
        public const string Aspect = Prefix + "Fields.Aspect";

        /// <summary>The square aspect ratio. Catalog key <c>PageKrafter/Fields.Square</c>.</summary>
        public const string Square = Prefix + "Fields.Square";

        /// <summary>The divider colour field. Catalog key <c>PageKrafter/Fields.LineColor</c>.</summary>
        public const string LineColor = Prefix + "Fields.LineColor";

        /// <summary>The divider thickness field. Catalog key <c>PageKrafter/Fields.Thickness</c>.</summary>
        public const string Thickness = Prefix + "Fields.Thickness";

        /// <summary>The divider style field. Catalog key <c>PageKrafter/Fields.LineStyle</c>.</summary>
        public const string LineStyle = Prefix + "Fields.LineStyle";

        /// <summary>The solid line. Catalog key <c>PageKrafter/Fields.Solid</c>.</summary>
        public const string Solid = Prefix + "Fields.Solid";

        /// <summary>The dashed line. Catalog key <c>PageKrafter/Fields.Dashed</c>.</summary>
        public const string Dashed = Prefix + "Fields.Dashed";

        /// <summary>The dotted line. Catalog key <c>PageKrafter/Fields.Dotted</c>.</summary>
        public const string Dotted = Prefix + "Fields.Dotted";

        /// <summary>The divider width field. Catalog key <c>PageKrafter/Fields.DividerWidth</c>.</summary>
        public const string DividerWidth = Prefix + "Fields.DividerWidth";

        /// <summary>The divider spacing field. Catalog key <c>PageKrafter/Fields.Spacing</c>.</summary>
        public const string Spacing = Prefix + "Fields.Spacing";

        /// <summary>The spacer height field. Catalog key <c>PageKrafter/Fields.Height</c>.</summary>
        public const string Height = Prefix + "Fields.Height";

        /// <summary>The HTML field. Catalog key <c>PageKrafter/Fields.HtmlMarkup</c>.</summary>
        public const string HtmlMarkup = Prefix + "Fields.HtmlMarkup";

        /// <summary>The HTML field help. Catalog key <c>PageKrafter/Fields.HtmlHelp</c>.</summary>
        public const string HtmlHelp = Prefix + "Fields.HtmlHelp";

        /// <summary>The page background field. Catalog key <c>PageKrafter/Fields.PageBackground</c>.</summary>
        public const string PageBackground = Prefix + "Fields.PageBackground";

        /// <summary>The page text colour field. Catalog key <c>PageKrafter/Fields.PageTextColor</c>.</summary>
        public const string PageTextColor = Prefix + "Fields.PageTextColor";

        /// <summary>The font family field. Catalog key <c>PageKrafter/Fields.FontFamily</c>.</summary>
        public const string FontFamily = Prefix + "Fields.FontFamily";

        /// <summary>The font family placeholder. Catalog key <c>PageKrafter/Fields.FontHint</c>.</summary>
        public const string FontHint = Prefix + "Fields.FontHint";

        /// <summary>The page max-width field. Catalog key <c>PageKrafter/Fields.PageMaxWidth</c>.</summary>
        public const string PageMaxWidth = Prefix + "Fields.PageMaxWidth";

        /// <summary>The page max-width example. Catalog key <c>PageKrafter/Fields.PageMaxWidthHint</c>.</summary>
        public const string PageMaxWidthHint = Prefix + "Fields.PageMaxWidthHint";

        /// <summary>The page padding field. Catalog key <c>PageKrafter/Fields.PagePadding</c>.</summary>
        public const string PagePadding = Prefix + "Fields.PagePadding";

        /// <summary>The page padding example. Catalog key <c>PageKrafter/Fields.PagePaddingHint</c>.</summary>
        public const string PagePaddingHint = Prefix + "Fields.PagePaddingHint";

        /// <summary>The content background field. Catalog key <c>PageKrafter/Fields.ContentBackground</c>.</summary>
        public const string ContentBackground = Prefix + "Fields.ContentBackground";

        /// <summary>The email content width field. Catalog key <c>PageKrafter/Fields.ContentWidthPx</c>.</summary>
        public const string ContentWidthPx = Prefix + "Fields.ContentWidthPx";

        /// <summary>The email content width help. Catalog key <c>PageKrafter/Fields.ContentWidthHelp</c>.</summary>
        public const string ContentWidthHelp = Prefix + "Fields.ContentWidthHelp";

        /// <summary>The section content width field. Catalog key <c>PageKrafter/Fields.SectionWidth</c>.</summary>
        public const string SectionWidth = Prefix + "Fields.SectionWidth";

        /// <summary>The section content width help. Catalog key <c>PageKrafter/Fields.SectionWidthHelp</c>.</summary>
        public const string SectionWidthHelp = Prefix + "Fields.SectionWidthHelp";

        /// <summary>The option that lets section content use the full width. Catalog key <c>PageKrafter/Fields.SectionFullWidth</c>.</summary>
        public const string SectionFullWidth = Prefix + "Fields.SectionFullWidth";

        /// <summary>The background image field. Catalog key <c>PageKrafter/Fields.BackgroundImage</c>.</summary>
        public const string BackgroundImage = Prefix + "Fields.BackgroundImage";

        /// <summary>The minimum height field. Catalog key <c>PageKrafter/Fields.MinHeight</c>.</summary>
        public const string MinHeight = Prefix + "Fields.MinHeight";

        /// <summary>The minimum height example. Catalog key <c>PageKrafter/Fields.MinHeightHint</c>.</summary>
        public const string MinHeightHint = Prefix + "Fields.MinHeightHint";

        /// <summary>The box HTML element field. Catalog key <c>PageKrafter/Fields.Element</c>.</summary>
        public const string Element = Prefix + "Fields.Element";

        /// <summary>The box max-width field. Catalog key <c>PageKrafter/Fields.BoxMaxWidth</c>.</summary>
        public const string BoxMaxWidth = Prefix + "Fields.BoxMaxWidth";

        /// <summary>The box max-width example. Catalog key <c>PageKrafter/Fields.BoxMaxWidthHint</c>.</summary>
        public const string BoxMaxWidthHint = Prefix + "Fields.BoxMaxWidthHint";

        /// <summary>The border field. Catalog key <c>PageKrafter/Fields.Border</c>.</summary>
        public const string Border = Prefix + "Fields.Border";

        /// <summary>The border example. Catalog key <c>PageKrafter/Fields.BorderHint</c>.</summary>
        public const string BorderHint = Prefix + "Fields.BorderHint";

        /// <summary>The shadow field. Catalog key <c>PageKrafter/Fields.Shadow</c>.</summary>
        public const string Shadow = Prefix + "Fields.Shadow";

        /// <summary>The shadow example. Catalog key <c>PageKrafter/Fields.ShadowHint</c>.</summary>
        public const string ShadowHint = Prefix + "Fields.ShadowHint";

        /// <summary>The column count field. Catalog key <c>PageKrafter/Fields.ColumnCount</c>.</summary>
        public const string ColumnCount = Prefix + "Fields.ColumnCount";

        /// <summary>The column width field. Catalog key <c>PageKrafter/Fields.Widths</c>.</summary>
        public const string Widths = Prefix + "Fields.Widths";

        /// <summary>The column gap field. Catalog key <c>PageKrafter/Fields.Gap</c>.</summary>
        public const string Gap = Prefix + "Fields.Gap";

        /// <summary>The column alignment field. Catalog key <c>PageKrafter/Fields.VerticalAlign</c>.</summary>
        public const string VerticalAlign = Prefix + "Fields.VerticalAlign";

        /// <summary>The option that stretches a column. Catalog key <c>PageKrafter/Fields.Stretch</c>.</summary>
        public const string Stretch = Prefix + "Fields.Stretch";

        /// <summary>The top alignment. Catalog key <c>PageKrafter/Fields.Top</c>.</summary>
        public const string Top = Prefix + "Fields.Top";

        /// <summary>The middle alignment. Catalog key <c>PageKrafter/Fields.Middle</c>.</summary>
        public const string Middle = Prefix + "Fields.Middle";

        /// <summary>The bottom alignment. Catalog key <c>PageKrafter/Fields.Bottom</c>.</summary>
        public const string Bottom = Prefix + "Fields.Bottom";

        /// <summary>The option that stacks columns on phones. Catalog key <c>PageKrafter/Fields.StackOnMobile</c>.</summary>
        public const string StackOnMobile = Prefix + "Fields.StackOnMobile";

        /// <summary>Equal column widths. Catalog key <c>PageKrafter/Fields.Equal</c>.</summary>
        public const string Equal = Prefix + "Fields.Equal";

        /// <summary>A narrow column beside a wide one. {0} is the ratio. Catalog key <c>PageKrafter/Fields.NarrowWide</c>.</summary>
        public const string NarrowWide = Prefix + "Fields.NarrowWide";

        /// <summary>A wide column beside a narrow one. {0} is the ratio. Catalog key <c>PageKrafter/Fields.WideNarrow</c>.</summary>
        public const string WideNarrow = Prefix + "Fields.WideNarrow";

        /// <summary>A sidebar on the left. {0} is the ratio. Catalog key <c>PageKrafter/Fields.SidebarLeft</c>.</summary>
        public const string SidebarLeft = Prefix + "Fields.SidebarLeft";

        /// <summary>A sidebar on the right. {0} is the ratio. Catalog key <c>PageKrafter/Fields.SidebarRight</c>.</summary>
        public const string SidebarRight = Prefix + "Fields.SidebarRight";

        /// <summary>A wide middle column. {0} is the ratio. Catalog key <c>PageKrafter/Fields.WideCentre</c>.</summary>
        public const string WideCentre = Prefix + "Fields.WideCentre";

        /// <summary>A wide left column. {0} is the ratio. Catalog key <c>PageKrafter/Fields.WideLeft</c>.</summary>
        public const string WideLeft = Prefix + "Fields.WideLeft";

        /// <summary>A wide right column. {0} is the ratio. Catalog key <c>PageKrafter/Fields.WideRight</c>.</summary>
        public const string WideRight = Prefix + "Fields.WideRight";

        /// <summary>Wide outer columns. {0} is the ratio. Catalog key <c>PageKrafter/Fields.WideOutsides</c>.</summary>
        public const string WideOutsides = Prefix + "Fields.WideOutsides";

        /// <summary>Wide inner columns. {0} is the ratio. Catalog key <c>PageKrafter/Fields.WideInsides</c>.</summary>
        public const string WideInsides = Prefix + "Fields.WideInsides";

        /// <summary>Column widths typed by the editor. {0} is the ratio. Catalog key <c>PageKrafter/Fields.Custom</c>.</summary>
        public const string Custom = Prefix + "Fields.Custom";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class Slots
    {
        /// <summary>The page's content slot. Catalog key <c>PageKrafter/Slots.Page</c>.</summary>
        public const string Page = Prefix + "Slots.Page";

        /// <summary>A section's content slot. Catalog key <c>PageKrafter/Slots.Section</c>.</summary>
        public const string Section = Prefix + "Slots.Section";

        /// <summary>A box's content slot. Catalog key <c>PageKrafter/Slots.Box</c>.</summary>
        public const string Box = Prefix + "Slots.Box";

        /// <summary>A numbered column. {0} is the column number. Catalog key <c>PageKrafter/Slots.Column</c>.</summary>
        public const string Column = Prefix + "Slots.Column";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class Templates
    {
        /// <summary>The two-column layout. Catalog key <c>PageKrafter/Templates.TwoColumns</c>.</summary>
        public const string TwoColumns = Prefix + "Templates.TwoColumns";

        /// <summary>The three-column layout. Catalog key <c>PageKrafter/Templates.ThreeColumns</c>.</summary>
        public const string ThreeColumns = Prefix + "Templates.ThreeColumns";

        /// <summary>The four-column layout. Catalog key <c>PageKrafter/Templates.FourColumns</c>.</summary>
        public const string FourColumns = Prefix + "Templates.FourColumns";

        /// <summary>The layout with a sidebar on the left. Catalog key <c>PageKrafter/Templates.SidebarLeft</c>.</summary>
        public const string SidebarLeft = Prefix + "Templates.SidebarLeft";

        /// <summary>The layout with a sidebar on the right. Catalog key <c>PageKrafter/Templates.SidebarRight</c>.</summary>
        public const string SidebarRight = Prefix + "Templates.SidebarRight";

        /// <summary>The hero banner section. Catalog key <c>PageKrafter/Templates.HeroBanner</c>.</summary>
        public const string HeroBanner = Prefix + "Templates.HeroBanner";

        /// <summary>The three-feature section. Catalog key <c>PageKrafter/Templates.ThreeFeatures</c>.</summary>
        public const string ThreeFeatures = Prefix + "Templates.ThreeFeatures";

        /// <summary>The image and text section. Catalog key <c>PageKrafter/Templates.ImageAndText</c>.</summary>
        public const string ImageAndText = Prefix + "Templates.ImageAndText";

        /// <summary>The call-to-action section. Catalog key <c>PageKrafter/Templates.CallToAction</c>.</summary>
        public const string CallToAction = Prefix + "Templates.CallToAction";

        /// <summary>The empty page. Catalog key <c>PageKrafter/Templates.BlankPage</c>.</summary>
        public const string BlankPage = Prefix + "Templates.BlankPage";

        /// <summary>The page with two columns. Catalog key <c>PageKrafter/Templates.TwoColumnPage</c>.</summary>
        public const string TwoColumnPage = Prefix + "Templates.TwoColumnPage";

        /// <summary>The page with three columns. Catalog key <c>PageKrafter/Templates.ThreeColumnPage</c>.</summary>
        public const string ThreeColumnPage = Prefix + "Templates.ThreeColumnPage";

        /// <summary>The page with a sidebar. Catalog key <c>PageKrafter/Templates.SidebarPage</c>.</summary>
        public const string SidebarPage = Prefix + "Templates.SidebarPage";

        /// <summary>The landing page. Catalog key <c>PageKrafter/Templates.LandingPage</c>.</summary>
        public const string LandingPage = Prefix + "Templates.LandingPage";

        /// <summary>The email hero image. Catalog key <c>PageKrafter/Templates.HeroImage</c>.</summary>
        public const string HeroImage = Prefix + "Templates.HeroImage";

        /// <summary>The email button row. Catalog key <c>PageKrafter/Templates.ButtonRow</c>.</summary>
        public const string ButtonRow = Prefix + "Templates.ButtonRow";

        /// <summary>The email footer. Catalog key <c>PageKrafter/Templates.Footer</c>.</summary>
        public const string Footer = Prefix + "Templates.Footer";

        /// <summary>The empty email. Catalog key <c>PageKrafter/Templates.BlankEmail</c>.</summary>
        public const string BlankEmail = Prefix + "Templates.BlankEmail";

        /// <summary>The newsletter email. Catalog key <c>PageKrafter/Templates.Newsletter</c>.</summary>
        public const string Newsletter = Prefix + "Templates.Newsletter";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class Samples
    {
        /// <summary>The heading a new heading block starts with. Catalog key <c>PageKrafter/Samples.YourHeading</c>.</summary>
        public const string YourHeading = Prefix + "Samples.YourHeading";

        /// <summary>The HTML a new text block starts with. Catalog key <c>PageKrafter/Samples.StartWriting</c>.</summary>
        public const string StartWriting = Prefix + "Samples.StartWriting";

        /// <summary>The label a new button starts with. Catalog key <c>PageKrafter/Samples.LearnMore</c>.</summary>
        public const string LearnMore = Prefix + "Samples.LearnMore";

        /// <summary>The HTML a new HTML block starts with. Catalog key <c>PageKrafter/Samples.CustomHtml</c>.</summary>
        public const string CustomHtml = Prefix + "Samples.CustomHtml";

        /// <summary>The placeholder paragraph in a template. Catalog key <c>PageKrafter/Samples.ShortText</c>.</summary>
        public const string ShortText = Prefix + "Samples.ShortText";

        /// <summary>The sidebar heading in a template. Catalog key <c>PageKrafter/Samples.Sidebar</c>.</summary>
        public const string Sidebar = Prefix + "Samples.Sidebar";

        /// <summary>The main-content heading in a template. Catalog key <c>PageKrafter/Samples.MainContent</c>.</summary>
        public const string MainContent = Prefix + "Samples.MainContent";

        /// <summary>The column heading in a template. Catalog key <c>PageKrafter/Samples.ColumnHeading</c>.</summary>
        public const string ColumnHeading = Prefix + "Samples.ColumnHeading";

        /// <summary>The hero headline in a template. Catalog key <c>PageKrafter/Samples.HeroHeadline</c>.</summary>
        public const string HeroHeadline = Prefix + "Samples.HeroHeadline";

        /// <summary>The hero supporting line in a template. Catalog key <c>PageKrafter/Samples.HeroSupport</c>.</summary>
        public const string HeroSupport = Prefix + "Samples.HeroSupport";

        /// <summary>The hero button in a template. Catalog key <c>PageKrafter/Samples.GetStarted</c>.</summary>
        public const string GetStarted = Prefix + "Samples.GetStarted";

        /// <summary>The features heading in a template. Catalog key <c>PageKrafter/Samples.WhyChoose</c>.</summary>
        public const string WhyChoose = Prefix + "Samples.WhyChoose";

        /// <summary>The first feature heading. Catalog key <c>PageKrafter/Samples.Fast</c>.</summary>
        public const string Fast = Prefix + "Samples.Fast";

        /// <summary>The second feature heading. Catalog key <c>PageKrafter/Samples.Reliable</c>.</summary>
        public const string Reliable = Prefix + "Samples.Reliable";

        /// <summary>The third feature heading. Catalog key <c>PageKrafter/Samples.Friendly</c>.</summary>
        public const string Friendly = Prefix + "Samples.Friendly";

        /// <summary>The image-and-text heading in a template. Catalog key <c>PageKrafter/Samples.TellStory</c>.</summary>
        public const string TellStory = Prefix + "Samples.TellStory";

        /// <summary>The image-and-text paragraph in a template. Catalog key <c>PageKrafter/Samples.TellStoryBody</c>.</summary>
        public const string TellStoryBody = Prefix + "Samples.TellStoryBody";

        /// <summary>The image-and-text button in a template. Catalog key <c>PageKrafter/Samples.FindOutMore</c>.</summary>
        public const string FindOutMore = Prefix + "Samples.FindOutMore";

        /// <summary>The call-to-action heading in a template. Catalog key <c>PageKrafter/Samples.Ready</c>.</summary>
        public const string Ready = Prefix + "Samples.Ready";

        /// <summary>The call-to-action paragraph in a template. Catalog key <c>PageKrafter/Samples.ReadyBody</c>.</summary>
        public const string ReadyBody = Prefix + "Samples.ReadyBody";

        /// <summary>The call-to-action button in a template. Catalog key <c>PageKrafter/Samples.ContactUs</c>.</summary>
        public const string ContactUs = Prefix + "Samples.ContactUs";

        /// <summary>The email hero heading. Catalog key <c>PageKrafter/Samples.EmailHeadline</c>.</summary>
        public const string EmailHeadline = Prefix + "Samples.EmailHeadline";

        /// <summary>The email button label. Catalog key <c>PageKrafter/Samples.ReadMore</c>.</summary>
        public const string ReadMore = Prefix + "Samples.ReadMore";

        /// <summary>The email button-row heading. Catalog key <c>PageKrafter/Samples.CallToAction</c>.</summary>
        public const string CallToAction = Prefix + "Samples.CallToAction";

        /// <summary>The company name in the newsletter. Catalog key <c>PageKrafter/Samples.YourCompany</c>.</summary>
        public const string YourCompany = Prefix + "Samples.YourCompany";

        /// <summary>The newsletter heading. Catalog key <c>PageKrafter/Samples.MonthNews</c>.</summary>
        public const string MonthNews = Prefix + "Samples.MonthNews";

        /// <summary>The newsletter introduction. Catalog key <c>PageKrafter/Samples.MonthIntro</c>.</summary>
        public const string MonthIntro = Prefix + "Samples.MonthIntro";

        /// <summary>The newsletter button. Catalog key <c>PageKrafter/Samples.ReadStory</c>.</summary>
        public const string ReadStory = Prefix + "Samples.ReadStory";

        /// <summary>The first newsletter column heading. Catalog key <c>PageKrafter/Samples.FirstStory</c>.</summary>
        public const string FirstStory = Prefix + "Samples.FirstStory";

        /// <summary>The second newsletter column heading. Catalog key <c>PageKrafter/Samples.SecondStory</c>.</summary>
        public const string SecondStory = Prefix + "Samples.SecondStory";

        /// <summary>The email footer. Catalog key <c>PageKrafter/Samples.FooterNote</c>.</summary>
        public const string FooterNote = Prefix + "Samples.FooterNote";

        /// <summary>The title a new page document starts with. Catalog key <c>PageKrafter/Samples.PageTitle</c>.</summary>
        public const string PageTitle = Prefix + "Samples.PageTitle";
    }

    /// <summary>Keys for this part of the editor.</summary>
    public static class Errors
    {
        /// <summary>Shown when the block cannot be used in this document. Catalog key <c>PageKrafter/Errors.NotAvailable</c>.</summary>
        public const string NotAvailable = Prefix + "Errors.NotAvailable";

        /// <summary>Shown when the block has nowhere to move. Catalog key <c>PageKrafter/Errors.CantMove</c>.</summary>
        public const string CantMove = Prefix + "Errors.CantMove";

        /// <summary>Shown when a block is dropped into its own contents. Catalog key <c>PageKrafter/Errors.CantMoveInside</c>.</summary>
        public const string CantMoveInside = Prefix + "Errors.CantMoveInside";

        /// <summary>Shown when the page block would be deleted. Catalog key <c>PageKrafter/Errors.CantDeletePage</c>.</summary>
        public const string CantDeletePage = Prefix + "Errors.CantDeletePage";

        /// <summary>Shown when the page block would be duplicated. Catalog key <c>PageKrafter/Errors.CantDuplicatePage</c>.</summary>
        public const string CantDuplicatePage = Prefix + "Errors.CantDuplicatePage";

        /// <summary>Shown when a section template is used as a page. Catalog key <c>PageKrafter/Errors.SectionTemplate</c>.</summary>
        public const string SectionTemplate = Prefix + "Errors.SectionTemplate";

        /// <summary>Shown when a template belongs to the other mode. {0} is emails or web pages. Catalog key <c>PageKrafter/Errors.TemplateFor</c>.</summary>
        public const string TemplateFor = Prefix + "Errors.TemplateFor";

        /// <summary>The word used for email documents. Catalog key <c>PageKrafter/Errors.Emails</c>.</summary>
        public const string Emails = Prefix + "Errors.Emails";

        /// <summary>The word used for web page documents. Catalog key <c>PageKrafter/Errors.WebPages</c>.</summary>
        public const string WebPages = Prefix + "Errors.WebPages";

        /// <summary>Shown when the drop target was removed. Catalog key <c>PageKrafter/Errors.DropGone</c>.</summary>
        public const string DropGone = Prefix + "Errors.DropGone";

        /// <summary>Shown when the parent block is not registered. Catalog key <c>PageKrafter/Errors.UnknownParent</c>.</summary>
        public const string UnknownParent = Prefix + "Errors.UnknownParent";

        /// <summary>Shown when the block does not fit the slot. Catalog key <c>PageKrafter/Errors.CantGoThere</c>.</summary>
        public const string CantGoThere = Prefix + "Errors.CantGoThere";

        /// <summary>Shown when one block cannot contain another. {0} is the child and {1} is the parent. Catalog key <c>PageKrafter/Errors.CantGoInside</c>.</summary>
        public const string CantGoInside = Prefix + "Errors.CantGoInside";

        /// <summary>Shown when a page template is dropped onto a slot. Catalog key <c>PageKrafter/Errors.PageTemplateApply</c>.</summary>
        public const string PageTemplateApply = Prefix + "Errors.PageTemplateApply";

        /// <summary>Shown when a template is saved without a name. Catalog key <c>PageKrafter/Errors.NeedName</c>.</summary>
        public const string NeedName = Prefix + "Errors.NeedName";

        /// <summary>Shown when a template name is too long. {0} is the limit. Catalog key <c>PageKrafter/Errors.NameTooLong</c>.</summary>
        public const string NameTooLong = Prefix + "Errors.NameTooLong";

        /// <summary>Shown when a page is saved as a section. Catalog key <c>PageKrafter/Errors.WholePageOnly</c>.</summary>
        public const string WholePageOnly = Prefix + "Errors.WholePageOnly";

        /// <summary>Shown when a section is saved as a page. Catalog key <c>PageKrafter/Errors.SectionOnly</c>.</summary>
        public const string SectionOnly = Prefix + "Errors.SectionOnly";

        /// <summary>Shown when a field's choices fail to load. Catalog key <c>PageKrafter/Errors.OptionsFailed</c>.</summary>
        public const string OptionsFailed = Prefix + "Errors.OptionsFailed";

        /// <summary>Shown when the file picker fails. Catalog key <c>PageKrafter/Errors.PickerFailed</c>.</summary>
        public const string PickerFailed = Prefix + "Errors.PickerFailed";

        /// <summary>Shown when saved page data has no content. Catalog key <c>PageKrafter/Errors.EmptyData</c>.</summary>
        public const string EmptyData = Prefix + "Errors.EmptyData";

        /// <summary>Shown when saved page data is not JSON. {0} is the parser detail. Catalog key <c>PageKrafter/Errors.InvalidJson</c>.</summary>
        public const string InvalidJson = Prefix + "Errors.InvalidJson";
    }
}