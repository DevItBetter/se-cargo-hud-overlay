using HarmonyLib;
using VRage.Utils;

namespace ClientPlugin;

internal static class HudDrawPatch
{
    public static void Apply(Harmony harmony)
    {
        var draw = AccessTools.Method("Sandbox.Game.Gui.MyGuiScreenHudSpace:Draw");
        if (draw == null)
        {
            MyLog.Default.Warning("CargoHudOverlay: the HUD's Draw method was not found, the overlay will not show");
            return;
        }
        harmony.Patch(draw, postfix: new HarmonyMethod(typeof(HudDrawPatch), nameof(AfterHudDraw)));
    }

    // False means the HUD itself is hidden.
    private static void AfterHudDraw(bool __result)
    {
        if (__result) CargoHudSessionComponent.DrawAfterHud();
    }
}
