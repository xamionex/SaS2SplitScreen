using HarmonyLib;
using LootHero.loot;
using ProjectMage.character;
using ProjectMage.player;

namespace SaS2SplitScreen;

/// The game gives both local players every map pickup. With personal loot only the player who picks it up receives it.
[HarmonyPatch]
internal static class PersonalLootPatch
{
    private const int TypeMaterial = 4;
    private const int TypeKey = 5;
    private const int AbilityFlag = 25;

    // The player whose prompt update is running, which is where map pickups are handed out.
    private static Player _picker;

    [HarmonyPatch(typeof(PlayerPrompts), "Update", typeof(Character))]
    [HarmonyPrefix]
    private static void Prompts_Update_Prefix(Player ___p) => _picker = ___p;

    [HarmonyPatch(typeof(PlayerPrompts), "Update", typeof(Character))]
    [HarmonyFinalizer]
    private static void Prompts_Update_Finalizer() => _picker = null;

    // Using a chest, switch or other object is handled from the same update and is not a map pickup.
    [HarmonyPatch(typeof(PlayerPrompts), "UseCharacter")]
    [HarmonyPrefix]
    private static void UseCharacter_Prefix(out Player __state)
    {
        __state = _picker;
        _picker = null;
    }

    [HarmonyPatch(typeof(PlayerPrompts), "UseCharacter")]
    [HarmonyFinalizer]
    private static void UseCharacter_Finalizer(Player __state) => _picker = __state;

    [HarmonyPatch(typeof(Player), "AddItem", typeof(int), typeof(int), typeof(int), typeof(bool))]
    [HarmonyPrefix]
    // ReSharper disable once InconsistentNaming
    private static bool AddItem_Prefix(Player __instance, int lootIdx, ref int __result)
    {
        if (_picker == null || __instance == _picker ||
            GlobalSettings.LootMode?.Value != GlobalSettings.ModePersonal || !SplitscreenPatch.IsLocalCoop() ||
            IsShared(LootCatalog.lootDef[lootIdx]))
            return true;

        __result = -1;
        return false;
    }

    // Keys, materials and abilities stay shared so neither player is locked out.
    private static bool IsShared(LootDef def) =>
        def.type is TypeMaterial or TypeKey || def.flags.Contains(AbilityFlag);
}
