using Barotrauma;
using Barotrauma.Plugins;
using Microsoft.Xna.Framework;

namespace BetterSingularityReactorAutomaticControl;

public sealed class Plugin : IBarotraumaPlugin
{
    internal static readonly IDebugConsole DebugConsole =
        PluginServiceProvider.GetService<IDebugConsole>();

    internal static readonly IHarmonyProvider HarmonyProvider =
        PluginServiceProvider.GetService<IHarmonyProvider>();

    public void Init()
    {
        if (AutoTempPatch.TryInstall(out string? error))
        {
            DebugConsole.NewMessage(
                "Installed the SingularityReactor.UpdateAutoTemp replacement patch.",
                Color.Lime);
        }
        else
        {
            DebugConsole.ThrowError(
                $"Could not install the SingularityReactor.UpdateAutoTemp patch. {error}");
        }
    }

    public void OnContentLoaded()
    {
    }

    public void Dispose()
    {
        // The plugin's Harmony instance is unpatched automatically by Barotrauma's
        // IHarmonyProvider when this plugin is unloaded.
    }
}
