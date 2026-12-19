using HarmonyLib;
using ProjectMage.gamestate;
using ProjectMage.player;
using ProjectMage.player.menu.levels;

namespace SaS2SplitScreen;

/// Joining with the keyboard gives Player 1 the first controller as well, so that controller can never join as Player 2.
/// This keeps it free while the title menus are open, like Salt and Sanctuary, and gives it back to Player 1 when nobody joined with it.
[HarmonyPatch]
internal static class KeyboardHostPatch
{
    private const int PressStartScreen = 5;

    // The unconnected controller slot Player 1 holds instead of the first one, or -1. The game reads a slot of -1 as a player who has not joined.
    private static int _heldSlot = -1;

    [HarmonyPatch(typeof(LevelPressStart), "Update")]
    [HarmonyPrefix]
    // ReSharper disable once InconsistentNaming
    private static void PressStart_Update_Prefix(LevelPressStart __instance, out bool __state)
    {
        // A player without a controller slot can only accept with the keyboard or mouse.
        var player = __instance.player;
        __state = player.ID == 0 && player.inputProfile.gamepadIdx < 0 && player.keys.keyAccept;
    }

    [HarmonyPatch(typeof(LevelPressStart), "Update")]
    [HarmonyPostfix]
    // ReSharper disable once InconsistentNaming
    private static void PressStart_Update_Postfix(LevelPressStart __instance, bool __state)
    {
        var host = __instance.player;
        if (host.ID != 0 || __instance.IsActive() || host.inputProfile.gamepadIdx < 0) return;

        _heldSlot = -1;
        if (!__state || GlobalSettings.ControllerJoinsAsPlayer2?.Value != true) return;

        var slot = FindUnconnectedSlot();
        if (slot < 0) return;

        _heldSlot = slot;
        host.inputProfile.gamepadIdx = slot;

        // The game only shows this prompt when Player 1 joined with a controller.
        var coop = PlayerMgr.player[1];
        if (coop.active) return;
        coop.charIdx = 1;
        coop.active = true;
        coop.inputProfile.gamepadIdx = -1;
        coop.menu.GetLevelByScreen(PressStartScreen).Activate();
    }

    [HarmonyPatch(typeof(GameSessionMgr), "NewGame")]
    [HarmonyPostfix]
    private static void NewGame_Postfix()
    {
        if (_heldSlot < 0) return;

        var host = PlayerMgr.player[0];
        if (!PlayerMgr.player[1].active && host.inputProfile.gamepadIdx == _heldSlot)
            host.inputProfile.gamepadIdx = 0;
        _heldSlot = -1;
    }

    /// Returns -1 when no controller is connected, because then there is nothing to keep free, or when every slot is taken.
    private static int FindUnconnectedSlot()
    {
        var pads = GlobalInputMgr.gps;
        var free = -1;
        var anyConnected = false;
        for (var i = 0; i < pads.Length; i++)
        {
            if (pads[i].IsConnected) anyConnected = true;
            else free = i;
        }

        return anyConnected ? free : -1;
    }
}
