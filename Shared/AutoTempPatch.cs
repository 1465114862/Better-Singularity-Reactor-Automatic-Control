using System.Reflection;
using Barotrauma;
using HarmonyLib;

namespace BetterSingularityReactorAutomaticControl;

internal static class AutoTempPatch
{
    private const string TargetTypeName = "HomeAndHarbor.SingularityReactor";
    private const string TargetMethodName = "UpdateAutoTemp";

    private static bool reportedFailure;

    internal static bool TryInstall(out string? error)
    {
        Type? targetType = FindTargetType();
        if (targetType == null)
        {
            error = $"Type '{TargetTypeName}' was not found. Is Home & Harbor installed and current?";
            return false;
        }

        MethodInfo? targetMethod = AccessTools.Method(
            targetType,
            TargetMethodName,
            new[]
            {
                typeof(float),
                typeof(float),
                typeof(Character)
            });

        if (targetMethod == null)
        {
            error = $"Method '{TargetTypeName}.{TargetMethodName}(float, float, Character)' was not found.";
            return false;
        }

        try
        {
            Plugin.HarmonyProvider.GetHarmony().Patch(
                original: targetMethod,
                prefix: new HarmonyMethod(
                    typeof(AutoTempPatch),
                    nameof(ReplaceVanillaAutoTemp)));

            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.ToString();
            return false;
        }
    }

    private static Type? FindTargetType()
    {
        Type? type = AccessTools.TypeByName(TargetTypeName);
        if (type != null)
        {
            return type;
        }

#if CLIENT
        const string dlcAssemblyName = "HomeAndHarborClient";
#else
        const string dlcAssemblyName = "HomeAndHarborServer";
#endif

        try
        {
            return Assembly.Load(new AssemblyName(dlcAssemblyName))
                .GetType(TargetTypeName, throwOnError: false);
        }
        catch
        {
            return null;
        }
    }

    // Returning false tells Harmony to skip the vanilla UpdateAutoTemp body.
    private static bool ReplaceVanillaAutoTemp(
        HomeAndHarbor.SingularityReactor __instance,
        float speed,
        float deltaTime,
        Character? operatingCharacter)
    {
        try
        {
            AutoTempReplacement.UpdateAutoTemp(
                __instance,
                speed,
                deltaTime,
                operatingCharacter);

            return false;
        }
        catch (NotImplementedException)
        {
            ReportFailureOnce(
                "The replacement method is still a placeholder. Vanilla auto-temp behavior is being used.");
        }
        catch (Exception ex)
        {
            ReportFailureOnce(
                $"The replacement method threw an exception; falling back to vanilla behavior.\n{ex}");
        }

        // Keep the reactor usable if the replacement cannot run.
        return true;
    }

    private static void ReportFailureOnce(string message)
    {
        if (reportedFailure)
        {
            return;
        }

        reportedFailure = true;
        Plugin.DebugConsole.AddWarning(message);
    }
}
