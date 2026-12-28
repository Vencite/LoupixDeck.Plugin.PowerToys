using System.Reflection;
using LoupixDeck.Plugin.PowerToys.PowerToys;
using LoupixDeck.Plugin.PowerToys.Commands;
using LoupixDeck.PluginSdk;

namespace LoupixDeck.Plugin.PowerToys;

public sealed class PowerToysPlugin : LoupixPlugin, IMenuContributor, IPluginSettingsPage
{
    public override PluginMetadata Metadata { get; } = new()
    {
        Id = "powertoys",
        Name = "PowerToys",
        Version = new Version(1, 0, 0),
        SdkVersion = SdkInfo.Version,
        Author = "Vencite",
        Description = "Control Microsoft PowerToys directly from LoupixDeck.",
        Icon = LoadEmbeddedIcon()
    };

    public override IEnumerable<IPluginCommand> GetCommands() => [..PowerToysHotkeyCommand.All, new OpacityCommand()];

    public IReadOnlyList<PluginSettingDescriptor> SettingsSchema => [];
    public void OnSettingsSaved() { }
    public IReadOnlyList<PluginSettingAction> SettingsActions { get; } =
    [
        new() { Label = "Check shortcuts", Invoke = () => Task.Run(CheckShortcuts) }
    ];

    private static string CheckShortcuts()
    {
        var processes = System.Diagnostics.Process.GetProcessesByName("PowerToys");
        string status = processes.Length > 0 ? "PowerToys running" : "PowerToys not detected";
        foreach (var process in processes) process.Dispose();
        return string.Join(Environment.NewLine, PowerToysHotkeyCommand.All.Cast<PowerToysHotkeyCommand>()
            .Select(c => $"{c.Definition.DisplayName} - " +
                (PowerToysSettingsReader.TryRead(c.Definition, out var key) ? key!.KeyCombination : "Missing or invalid"))
            .Prepend(status));
    }

    public override IReadOnlyList<CommandGroupDescriptor> GetCommandGroups() =>
    [
        new() { Group = "PowerToys", Description = "Microsoft PowerToys shortcuts", Icon = "\U000F1064" }
    ];

    public Task<IReadOnlyList<MenuNode>> GetMenuNodes(ButtonTargets target)
    {
        if ((target & (ButtonTargets.TouchButton | ButtonTargets.SimpleButton)) == 0)
            return Task.FromResult<IReadOnlyList<MenuNode>>([]);

        var folders = PowerToysHotkeyCommand.All.Cast<PowerToysHotkeyCommand>()
            .GroupBy(command => command.Definition.Group)
            .Select(group => new MenuNode
            {
                Name = group.Key,
                Children = group.Select(command => new MenuNode
                {
                    Name = command.Descriptor.DisplayName,
                    CommandName = command.Descriptor.CommandName
                }).ToArray()
            }).ToArray();

        return Task.FromResult<IReadOnlyList<MenuNode>>(
            [new MenuNode { Name = "PowerToys", Children = folders }]);
    }

    private static byte[] LoadEmbeddedIcon()
    {
        using Stream stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("LoupixDeck.Plugin.PowerToys.icon.png")
            ?? throw new InvalidOperationException("Embedded plugin icon was not found.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
