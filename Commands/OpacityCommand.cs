using LoupixDeck.PluginSdk;

namespace LoupixDeck.Plugin.PowerToys.Commands;

internal sealed class OpacityCommand : IAdjustmentCommand
{
    public CommandDescriptor Descriptor { get; } = new()
    {
        CommandName = "PowerToys.AlwaysOnTop.Opacity", DisplayName = "Window opacity",
        Group = "PowerToys", Icon = "\U000F05CC"
    };

    public ButtonTargets SupportedTargets => ButtonTargets.RotaryEncoder;
    public Task Execute(CommandContext ctx) => ApplyReset(ctx);
    public Task ApplyReset(CommandContext ctx) => Action("Toggle").Execute(ctx);
    public Task ApplyAdjustment(CommandContext ctx, int ticks) => ticks == 0 ? Task.CompletedTask :
        Action(ticks > 0 ? "IncreaseOpacity" : "DecreaseOpacity").Send(ctx, Math.Abs(Math.Clamp(ticks, -20, 20)));

    private static PowerToysHotkeyCommand Action(string name) =>
        PowerToysHotkeyCommand.All.Cast<PowerToysHotkeyCommand>().Single(c =>
            c.Descriptor.CommandName == "PowerToys.AlwaysOnTop." + name);
}
