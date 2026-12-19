using BepInEx.Configuration;

namespace SaS2SplitScreen;

public static class GlobalSettings
{
    // Auto-disable: fall back to the normal shared-screen co-op camera while it is the better view.
    private const string ModeScreenWidth = "Screen Width";
    public const string ModeCustomDistance = "Custom Distance";
    public static ConfigEntry<bool> SplitscreenEnabled;
    public static ConfigEntry<bool> IndependentDoors;
    public static ConfigEntry<bool> ControllerJoinsAsPlayer2;
    public static ConfigEntry<bool> Diagnostics;
    public static readonly string[] DistanceModes = [ModeScreenWidth, ModeCustomDistance];

    public static ConfigEntry<bool> AutoDisableWhenClose;
    public static ConfigEntry<bool> AutoDisableInBossFights;
    public static ConfigEntry<string> SoundMode;
    public static ConfigEntry<string> PlayerProgress;
    public static ConfigEntry<string> LootMode;
    public static ConfigEntry<bool> MenuScalingEnabled;
    public static ConfigEntry<float> MenuScale;
    public static ConfigEntry<float> SkillTreeScale;
    public const string ModeVanilla = "Vanilla";
    public const string ModeMerge = "Merge";
    public const string ModeReplace = "Replace";
    public const string ModePersonal = "Personal";
    public static readonly string[] ProgressModes = [ModeVanilla, ModeMerge, ModeReplace];
    public static readonly string[] LootModes = [ModeVanilla, ModePersonal];
    public const string SoundNearest = "Nearest Player";
    public const string SoundCentered = "Centered";
    public const string SoundHalves = "Screen Halves";
    public static readonly string[] SoundModes = [SoundNearest, SoundCentered, SoundHalves];
    public static ConfigEntry<string> AutoDisableDistanceMode;
    public static ConfigEntry<int> AutoDisableCustomDistance;

    public static void Bind(ConfigFile cfg)
    {
        const string section = "Splitscreen";
        SplitscreenEnabled = cfg.Bind(section, "Splitscreen", true,
            "Splits the screen vertically in local co-op.\n" +
            "Left half shows Player 1's view; right half shows Player 2's view.");
        IndependentDoors = cfg.Bind(section, "Allow P1 and P2 to travel through doors independently", true,
            "When enabled, walking through a layer-change door moves only the triggering player.\n" +
            "The other player stays where they are.");
        ControllerJoinsAsPlayer2 = cfg.Bind(section, "ControllerJoinsAsPlayer2", true,
            "When Player 1 starts with the keyboard or mouse, the first controller can join as Player 2, like in Salt and Sanctuary.\n" +
            "If it does not join, it controls Player 1 together with the keyboard once the game loads. When disabled, the first controller always belongs to Player 1.");
        AutoDisableWhenClose = cfg.Bind(section, "AutoDisableWhenClose", false,
            "Temporarily switches back to the normal shared screen while the players are close together, and splits again as soon as they move apart.\n" +
            "\"Close\" is decided by AutoDisableDistanceMode. Players on different layers (one inside a cave, one outside) are never merged.");
        AutoDisableInBossFights = cfg.Bind(section, "AutoDisableInBossFights", true,
            "Temporarily switches back to the normal shared screen whenever the game itself takes over the camera: boss arenas, boss intros, cutscenes, NPC and script focus, death and level-up messages, resting.\n" +
            "Only happens while the players are close (see AutoDisableDistanceMode); players who are far apart keep their own halves, because one shared camera can't show both.");
        SoundMode = cfg.Bind(section, "SoundMode", SoundNearest,
            new ConfigDescription(
                "How positional sounds are panned in co-op. Nearest Player pans around the closer player, Centered plays everything in the middle, Screen Halves pans into the closer player's half (P1 left, P2 right).",
                new AcceptableValueList<string>(SoundModes)));
        PlayerProgress = cfg.Bind(section, "PlayerProgress", ModeVanilla,
            new ConfigDescription(
                "How the host's world progress is copied to Player 2 when their character is loaded. Vanilla copies nothing. Merge keeps Player 2's progress and adds the host's, with the host's keys and abilities. Replace overwrites Player 2's world progress with the host's. The result is saved to Player 2's character, so back it up first.",
                new AcceptableValueList<string>(ProgressModes)));
        LootMode = cfg.Bind(section, "LootMode", ModeVanilla,
            new ConfigDescription(
                "Who receives map pickups in local co-op. Vanilla gives both players every pickup. Personal gives it to the player who picks it up. Keys, materials and abilities are always shared.",
                new AcceptableValueList<string>(LootModes)));
        MenuScalingEnabled = cfg.Bind(section, "MenuScalingEnabled", false,
            "Shrink the in-game menus while the view is split. The skill tree has its own scale.");
        MenuScale = cfg.Bind(section, "MenuScale", 0.85f,
            new ConfigDescription("Size of the in-game menus except the skill tree while the view is split and Menu Scaling is on. 1 is the normal size.",
                new AcceptableValueRange<float>(0.5f, 1f)));
        SkillTreeScale = cfg.Bind(section, "SkillTreeScale", 1f,
            new ConfigDescription("Size of the skill tree while the view is split. 1 is the normal size.",
                new AcceptableValueRange<float>(0.5f, 1f)));
        AutoDisableDistanceMode = cfg.Bind(section, "AutoDisableDistanceMode", ModeScreenWidth,
            new ConfigDescription(
                "What counts as \"close\" for both auto-disable options.\n" +
                "Screen Width: both players fit on a single screen (this is the largest distance that works).\n" +
                "Custom Distance: the players are within AutoDisableCustomDistance meters of each other, and also fit on a single screen.",
                new AcceptableValueList<string>(DistanceModes)));
        AutoDisableCustomDistance = cfg.Bind(section, "AutoDisableCustomDistance", 10,
            new ConfigDescription(
                "Used when AutoDisableDistanceMode is Custom Distance. Straight-line distance between the two characters, in meters.\n" +
                "A meter here is the height of a player divided by 1.8, so a player is about 1.8 m tall and a door about 2 m.\n" +
                "Values larger than what fits on one screen have no extra effect. The log prints the exact size of one screen in meters ([Splitscreen] Auto-disable scale).",
                new AcceptableValueRange<int>(1, 50)));

        // Developer tooling. Deliberately NOT registered with Mod Options (see Plugin.TryRegisterModOptions); it only exists in the BepInEx config file.
        Diagnostics = cfg.Bind("Debug", "Diagnostics", false,
            "Developer tooling for splitscreen rendering. When enabled: F11 cycles diagnostic views (per-stage render captures, one player's pass on both halves, etc.)\n" +
            "and the per-pass [BG]/[GLOBAL]/[DIAG] lines are written to the log. Leave disabled for normal play.");
    }
}