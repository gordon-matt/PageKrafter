using Microsoft.JSInterop;

namespace PageKrafter.Demo;

/// <summary>The demo file picker. It tells the script which empty-library sentence to show.</summary>
public sealed class DemoFilePicker(IJSRuntime js, IStringLocalizer text) : JsFilePicker(js, "DemoFiles.pick")
{
    /// <inheritdoc/>
    protected override object CreateArgument(FilePickRequest request) => new Dictionary<string, object?>
    {
        ["kind"] = request.Kind.ToString().ToLowerInvariant(),
        ["title"] = request.Title,
        ["current"] = request.Current,
        ["empty"] = (string)text[Empty(request.Kind)],
        ["cancel"] = (string)text[PageKrafterStrings.Chrome.Cancel],
        ["choose"] = (string)text[PageKrafterDemoStrings.ChooseFile],
    };

    private static string Empty(FilePickerKind kind) => kind switch
    {
        FilePickerKind.Video => PageKrafterDemoStrings.NoVideoFiles,
        FilePickerKind.Image => PageKrafterDemoStrings.NoImageFiles,
        _ => PageKrafterDemoStrings.NoFiles,
    };
}