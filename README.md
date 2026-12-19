# SaS2SplitScreen

## (Testing)

Adds vertical splitscreen support for local co-op in Salt and Sacrifice, configurable
using [Mod Options](https://www.nexusmods.com/saltandsacrifice/mods/40)

Made with https://github.com/xamionex/SaltAndSacrificeBepInExTemplate

## Auto-Disable

Optional (both off by default), under the **Auto-Disable** tab in Mod Options. While active, the view falls back to the normal shared-screen co-op camera and splits again when it stops applying.

| Option                              | What it does                                                                                                                                                                                                                                 |
|-------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Auto-Disable When Players Are Close | Merge the screens while the players are close together.                                                                                                                                                                                      |
| Auto-Disable in Boss-esque Fights   | Merge the screens while the game itself controls the camera (boss arenas and intros, cutscenes, NPC/script focus, deaths, big messages, resting). Only while the players are close, since one camera cannot frame players who are far apart. |
| Auto-Disable Distance               | What "close" means: **Screen Width** (both players fit on one screen) or **Custom Distance**.                                                                                                                                                |
| Custom Distance (meters)            | Used by Custom Distance. Straight-line distance between the characters. A player is 1.8 m tall, so a meter is the player's height divided by 1.8. Anything above what fits on one screen has no extra effect.                                |

Players on different layers (for example one inside a cave) are never merged. The exact size of one screen in meters is written to the log as `[Splitscreen] Auto-disable scale`.

## Sound

Sound Panning picks how positional sounds are placed in co-op: Nearest Player (default), Centered, or Screen Halves (P1 left, P2 right).

## Keyboard and controller

First Controller Can Be Player 2 (on by default) works like Salt and Sanctuary: start with the keyboard or mouse, then press A (Cross) on the first controller to join as Player 2. \
If the controller does not join, it controls Player 1 together with the keyboard once the game loads. \
Starting with the controller still makes it Player 1. The controller has to be connected before Player 1 starts.

## Co-op options

All of these default to the game's own behaviour.

- Player 2 Progress: Merge or Replace copies the host's world progress to Player 2 when their character is loaded, so bosses the host beat stay beaten. Both characters must be on the same New Game+ level. The result is saved to Player 2's character, so back it up first.
- Loot: Personal gives a map pickup only to the player who picks it up. Keys, materials and abilities stay shared.
- Menu Scaling, Menu Scale and Skill Tree Scale shrink menus while the view is split.

## Camera takeovers

Boss intros, boss arenas, focus shots (cutscenes, NPC conversations, deaths), big messages and resting move the camera in vanilla. \
In splitscreen each half now follows the takeover that concerns its player:
- the intro swings to the boss and back,
- an arena frames the boss for the players inside it,
- a focus shot moves only the half of the player it happens near (a trigger one player walks into no longer moves the other player's view),
- and a message pulls in on each player.
- Zoom is shared by both halves.

## Developer diagnostics

The BepInEx config entry `Debug > Diagnostics` (default off, not shown in Mod Options) enables F11 diagnostic views and extra render logging.
