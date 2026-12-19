using System;
using System.Collections.Generic;
using Chronicler.skilltree;
using Common;
using HarmonyLib;
using Menumancer.UIFormat;
using ProjectMage.player.menu;
using ProjectMage.player.menu.levels;

namespace SaS2SplitScreen;

/// Shrinks in-game menus while the view is split. The HUD and menus added by mods are left alone.
[HarmonyPatch]
internal static class MenuScalePatch
{
    private const int HudLevels = 5;
    private const int SecondBossBar = 77;

    private static PlayerMenu _drawing;

    [HarmonyPatch(typeof(PlayerMenu), "Draw")]
    [HarmonyPrefix]
    // ReSharper disable once InconsistentNaming
    private static void Menu_Draw_Prefix(PlayerMenu __instance) => _drawing = __instance;

    [HarmonyPatch(typeof(PlayerMenu), "Draw")]
    [HarmonyFinalizer]
    private static void Menu_Draw_Finalizer() => _drawing = null;

    [HarmonyPatch(typeof(UIScreen), "Draw")]
    [HarmonyPrefix]
    // ReSharper disable once InconsistentNaming
    private static void Screen_Draw_Prefix(UIScreen __instance, ref Vector2 loc, ref float scale)
    {
        if (_drawing == null || !SplitscreenPatch.SplitActive) return;

        var factor = FactorFor(__instance);
        if (factor >= 1f) return;

        // Keep the menu centred where the full size one would be.
        loc += __instance.GetSize() * scale * (1f - factor) * 0.5f;
        scale *= factor;
    }

    // The game maps the mouse as if the skill tree were drawn at full size.
    [HarmonyPatch(typeof(SkillTreeDraw), "GetRealLoc")]
    [HarmonyPrefix]
    private static void SkillTree_GetRealLoc_Prefix(ref Vector2 screenLoc)
    {
        if (SplitscreenPatch.SplitActive) screenLoc /= Clamp(GlobalSettings.SkillTreeScale.Value);
    }

    private static float FactorFor(UIScreen screen)
    {
        if (AccessTools.Field(typeof(PlayerMenu), "level").GetValue(_drawing) is not List<LevelBase> levels) return 1f;

        var screenField = AccessTools.Field(typeof(LevelBase), "screen");
        var index = levels.FindIndex(level => ReferenceEquals(screenField.GetValue(level), screen));
        if (index < HudLevels || index == SecondBossBar || levels[index].GetType().Assembly != typeof(LevelBase).Assembly)
            return 1f;

        if (levels[index] is LevelSkillTree)
            return Clamp(GlobalSettings.SkillTreeScale.Value);

        return GlobalSettings.MenuScalingEnabled.Value ? Clamp(GlobalSettings.MenuScale.Value) : 1f;
    }

    private static float Clamp(float value) => Math.Max(0.5f, Math.Min(1f, value));
}
