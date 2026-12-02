namespace PageKrafter.Demo.Blocks;

public partial class CalloutTonePicker
{
    private string Current => CalloutBlock.ToneFor(Value).Key;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    private string Show(string? value) => string.IsNullOrEmpty(value)
        ? string.Empty
        : value.StartsWith(PageKrafterStrings.Prefix, StringComparison.Ordinal) ? Localizer[value] : value;
}