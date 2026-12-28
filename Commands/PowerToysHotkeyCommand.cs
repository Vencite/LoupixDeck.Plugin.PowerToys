using LoupixDeck.Plugin.PowerToys.PowerToys;
using LoupixDeck.PluginSdk;

namespace LoupixDeck.Plugin.PowerToys.Commands;

public sealed class PowerToysHotkeyCommand(PowerToysHotkeyDefinition definition) : IPluginCommand
{
    public PowerToysHotkeyDefinition Definition => definition;
    private const string Clipboard = "Clipboard";
    private const string WindowLayout = "Window & Layout";
    private const string Mouse = "Mouse";
    private const string Tools = "Tools";
    private const string LaunchSearch = "Launch & Search";

    public static IReadOnlyList<IPluginCommand> All { get; } =
    [
        Create("PowerToys.AdvancedPaste.Activate", "Advanced Paste", Clipboard, "AdvancedPaste", "\U000F0147", "properties", "advanced-paste-ui-hotkey"),
        Create("PowerToys.AdvancedPaste.PlainText", "Paste as Plain Text", Clipboard, "AdvancedPaste", "\U000F0192", "properties", "paste-as-plain-hotkey"),
        Create("PowerToys.AdvancedPaste.Markdown", "Paste as Markdown", Clipboard, "AdvancedPaste", "\U000F0274", "properties", "paste-as-markdown-hotkey"),
        Create("PowerToys.AdvancedPaste.Json", "Paste as JSON", Clipboard, "AdvancedPaste", "\U000F0626", "properties", "paste-as-json-hotkey"),
        Create("PowerToys.AlwaysOnTop.Toggle", "Always On Top", WindowLayout, "AlwaysOnTop", "\U000F0403", "properties", "hotkey", "value"),
        Create("PowerToys.AlwaysOnTop.IncreaseOpacity", "Increase Opacity", WindowLayout, "AlwaysOnTop", "\U000F0417", "properties", "increase-opacity-hotkey", "value"),
        Create("PowerToys.AlwaysOnTop.DecreaseOpacity", "Decrease Opacity", WindowLayout, "AlwaysOnTop", "\U000F0376", "properties", "decrease-opacity-hotkey", "value"),
        Create("PowerToys.FancyZones.Editor", "FancyZones Editor", WindowLayout, "FancyZones", "\U000F0F8D", "properties", "fancyzones_editor_hotkey", "value"),
        Create("PowerToys.CropAndLock.Thumbnail", "Crop and Lock Thumbnail", WindowLayout, "CropAndLock", "\U000F0E57", "properties", "thumbnail-hotkey", "value"),
        Create("PowerToys.CropAndLock.Reparent", "Crop and Lock Reparent", WindowLayout, "CropAndLock", "\U000F019E", "properties", "reparent-hotkey", "value"),
        Create("PowerToys.CropAndLock.Screenshot", "Crop and Lock Screenshot", WindowLayout, "CropAndLock", "\U000F0D5D", "properties", "screenshot-hotkey", "value"),
        Create("PowerToys.Workspaces.Activate", "Workspaces", WindowLayout, "Workspaces", "\U000F056E", "properties", "hotkey", "value"),
        Create("PowerToys.MouseHighlighter.Toggle", "Mouse Highlighter", Mouse, "MouseHighlighter", "\U000F037D", "properties", "activation_shortcut"),
        Create("PowerToys.MouseJump.Activate", "Mouse Jump", Mouse, "MouseJump", "\U000F01BE", "properties", "activation_shortcut"),
        Create("PowerToys.MouseCrosshairs.Toggle", "Mouse Pointer Crosshairs", Mouse, "MousePointerCrosshairs", "\U000F01A4", "properties", "activation_shortcut"),
        Create("PowerToys.CursorWrap.Toggle", "Cursor Wrap", Mouse, "CursorWrap", "\U000F084E", "properties", "activation_shortcut"),
        Create("PowerToys.MouseCrosshairs.Glide", "Gliding Cursor", Mouse, "MousePointerCrosshairs", "\U000F01A3", "properties", "gliding_cursor_activation_shortcut"),
        Create("PowerToys.ColorPicker.Activate", "Color Picker", Tools, "ColorPicker", "\U000F020A", "properties", "ActivationShortcut"),
        Create("PowerToys.TextExtractor.Activate", "Text Extractor", Tools, "TextExtractor", "\U000F113D", "properties", "ActivationShortcut"),
        Create("PowerToys.MeasureTool.Activate", "Screen Ruler", Tools, "Measure Tool", "\U000F046D", "properties", "ActivationShortcut"),
        Create("PowerToys.Peek.Activate", "Peek", Tools, "Peek", "\U000F0208", "properties", "ActivationShortcut"),
        Create("PowerToys.PowerLauncher.Activate", "PowerToys Run", LaunchSearch, "PowerToys Run", "\U000F0349", "properties", "open_powerlauncher"),
        Create("PowerToys.ShortcutGuide.Activate", "Shortcut Guide", LaunchSearch, "Shortcut Guide", "\U000F030C", "properties", "open_shortcutguide")
    ];

    public CommandDescriptor Descriptor { get; } = new()
    {
        CommandName = definition.CommandId,
        DisplayName = definition.DisplayName,
        Group = "PowerToys",
        Icon = definition.Icon,
        ButtonLayout = new()
        {
            Mode = ButtonLayoutMode.Custom,
            Layers =
            [
                new() { Kind = ButtonLayerKind.Symbol, Glyph = definition.Icon, IconScale = 0.5, OffsetY = -12 },
                new() { Kind = ButtonLayerKind.Text, Text = Caption(definition.DisplayName),
                    TextSize = 12, BoxWidth = 86, BoxHeight = 20, OffsetY = 26 }
            ]
        },
        HiddenFromMenu = true
    };

    private static string Caption(string name) => name switch
    {
        "Advanced Paste" => "Adv. Paste",
        "Paste as Plain Text" => "Plain text",
        "Paste as Markdown" => "Markdown",
        "Paste as JSON" => "JSON",
        "Always On Top" => "On top",
        "Increase Opacity" => "Opacity +",
        "Decrease Opacity" => "Opacity -",
        "FancyZones Editor" => "FancyZones",
        "Crop and Lock Thumbnail" => "Thumbnail",
        "Crop and Lock Reparent" => "Reparent",
        "Crop and Lock Screenshot" => "Screenshot",
        "Mouse Highlighter" => "Highlight",
        "Mouse Pointer Crosshairs" => "Crosshairs",
        "Gliding Cursor" => "Glide",
        "Cursor Wrap" => "Wrap",
        "Color Picker" => "Pick color",
        "Text Extractor" => "Grab text",
        "Screen Ruler" => "Ruler",
        "PowerToys Run" => "Run",
        "Shortcut Guide" => "Shortcuts",
        _ => name
    };

    public ButtonTargets SupportedTargets => ButtonTargets.TouchButton | ButtonTargets.SimpleButton;

    public Task Execute(CommandContext ctx) => Send(ctx, 1);

    internal Task Send(CommandContext ctx, int count)
    {
        if (!PowerToysSettingsReader.TryRead(definition, out var hotkey))
        {
            ctx.Host.Logger.Warn($"PowerToys {definition.DisplayName} shortcut is missing or invalid.");
            return Task.CompletedTask;
        }

        try
        {
            for (int i = 0; i < count; i++)
            {
                if (ctx.Host.Input.SendKeyCombination(hotkey!.KeyCombination)) continue;
                ctx.Host.Logger.Warn($"PowerToys {definition.DisplayName} shortcut was rejected by the input backend.");
                break;
            }
        }
        catch (Exception exception)
        {
            ctx.Host.Logger.Error($"Failed to execute PowerToys {definition.DisplayName} shortcut.", exception);
        }
        return Task.CompletedTask;
    }

    private static IPluginCommand Create(string id, string name, string group, string module, string icon,
        params string[] path) => new PowerToysHotkeyCommand(new(id, name, group, module, path, icon));
}
