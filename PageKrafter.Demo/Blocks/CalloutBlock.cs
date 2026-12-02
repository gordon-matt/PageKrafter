namespace PageKrafter.Demo.Blocks;

/// <summary>A host block written as a Razor component, with a slot for child blocks and a custom field editor.</summary>
public sealed class CalloutBlock(IStringLocalizer text) : ComponentBlockDefinition<CalloutView>
{
    public const string ToneEditor = "demo.callout-tone";

    private static readonly IReadOnlyList<SlotDefinition> Slots = [new(SlotDefinition.Default, PageKrafterDemoStrings.CalloutSlot)];

    public static IReadOnlyList<CalloutTone> Tones { get; } =
    [
        new("info", PageKrafterDemoStrings.Info, "#2563eb", "#eff6ff"),
        new("success", PageKrafterDemoStrings.Success, "#16a34a", "#f0fdf4"),
        new("warning", PageKrafterDemoStrings.Warning, "#d97706", "#fffbeb"),
        new("danger", PageKrafterDemoStrings.Danger, "#dc2626", "#fef2f2"),
    ];

    public override string Type => "demo.callout";

    public override string Label => PageKrafterDemoStrings.Callout;

    public override string Category => PageKrafterDemoStrings.CategoryDemo;

    public override string Icon => BlockIcons.Callout;

    public override string Description => PageKrafterDemoStrings.CalloutDescription;

    public override IReadOnlyList<BlockField> Fields =>
    [
        BlockField.Text("title", PageKrafterDemoStrings.Title, text[PageKrafterDemoStrings.GoodToKnow]),
        new BlockField { Name = "tone", Label = PageKrafterDemoStrings.Tone, Editor = ToneEditor, DefaultValue = "info" },
    ];

    public override IReadOnlyList<SlotDefinition> GetSlots(BlockNode node) => Slots;

    public override BlockNode Create() =>
        base.Create().Add(Nodes.Text(text[PageKrafterDemoStrings.CalloutBody]));

    public override string Summarize(BlockNode node) => node.Get("title") ?? string.Empty;

    public static CalloutTone ToneFor(string? key) => Tones.FirstOrDefault(tone => tone.Key == key) ?? Tones[0];
}

public sealed record CalloutTone(string Key, string Label, string Border, string Background);