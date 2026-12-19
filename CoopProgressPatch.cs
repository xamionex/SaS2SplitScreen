using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LootHero.loot;
using ProjectMage.gamestate;
using ProjectMage.player;

namespace SaS2SplitScreen;

/// Local co-op only counts something as done when both characters have the flag, so a new Player 2 brings back what the host already beat.
/// This copies the host's progress to Player 2 once, each time Player 2's character is loaded. It is saved with that character at the next save.
[HarmonyPatch]
internal static class CoopProgressPatch
{
    private static readonly Action<Player, int, int> AddItem =
        (player, lootIdx, count) => AccessTools.Method(typeof(Player), "AddItem", [typeof(int), typeof(int)])
            .Invoke(player, [lootIdx, count]);

    private static readonly string[] AbilityItems =
        ["grappling_hook", "power_stones", "moon_stone", "parachute", "truedevour"];

    // A newly loaded character has a new flag list, which is how a load is told apart from another frame.
    private static List<string> _applied;

    [HarmonyPatch(typeof(Player), "Update")]
    [HarmonyPostfix]
    // ReSharper disable once InconsistentNaming
    private static void Player_Update_Postfix(Player __instance)
    {
        var mode = GlobalSettings.PlayerProgress?.Value;
        if (mode is null or GlobalSettings.ModeVanilla || GameState.state != 1 || !SplitscreenPatch.IsLocalCoop())
            return;

        var coop = SplitscreenPatch.CoopPlayer();
        var main = SplitscreenPatch.MainPlayer();
        if (__instance != coop || main == null || coop == main || ReferenceEquals(coop.flags.flags, _applied)) return;

        _applied = coop.flags.flags;
        try
        {
            Apply(main, coop, mode == GlobalSettings.ModeReplace);
        }
        catch (Exception ex)
        {
            SaS2SplitScreen.Instance?.Log.LogError("[Co-op Progress] Could not copy the host's progress: " + ex);
        }
    }

    private static void Apply(Player main, Player coop, bool replace)
    {
        if (main.flags.ngLevel != coop.flags.ngLevel)
        {
            SaS2SplitScreen.Instance?.Log.LogInfo(
                "[Co-op Progress] The players are on different New Game+ levels, so progress is not copied.");
            return;
        }

        if (replace)
            coop.flags.flags.RemoveAll(IsWorldFlag);

        var added = main.flags.flags.Where(IsWorldFlag).Except(coop.flags.flags).ToList();
        coop.flags.flags.AddRange(added);

        var items = 0;
        foreach (var item in main.equipment.invItem.ToList())
        {
            if (item.count <= 0 || item.lootIdx < 0 || item.lootIdx >= LootCatalog.lootDef.Count) continue;
            if (!IsProgressItem(LootCatalog.lootDef[item.lootIdx]) ||
                coop.equipment.invItem.Any(owned => owned.lootIdx == item.lootIdx))
                continue;

            AddItem(coop, item.lootIdx, 1);
            items++;
        }

        coop.missions.UpdateCompletedMissions();
        AccessTools.Field(GameSessionMgr.gameSession.GetType(), "needsCheckClosed")
            .SetValue(GameSessionMgr.gameSession, true);
        SaS2SplitScreen.Instance?.Log.LogInfo(
            "[Co-op Progress] Gave Player 2 " + added.Count + " progress flags and " + items + " key or ability items from the host.");
    }

    // Rewards are tied to progress flags, so without these items Player 2 could never get them.
    private static bool IsProgressItem(LootDef def) =>
        def.type == 5 || AbilityItems.Contains(def.name);

    /// New Game+ level, crafting achievements, one time gifts and other mods' data belong to the character.
    private static bool IsWorldFlag(string flag) =>
        !string.IsNullOrEmpty(flag) && flag != "mdc_give_hp" &&
        !flag.StartsWith("$&ng_", StringComparison.Ordinal) &&
        !flag.StartsWith("crft_", StringComparison.Ordinal) &&
        !flag.StartsWith("amione.", StringComparison.Ordinal);
}
