# Drone Warfare 2.0

A single-player BepInEx 5 mod for **Nuclear Option 0.35** on Windows. Fly a nine-gate practice circuit, inspect three airframes, or put a drone model on a mission aircraft. The in-game controls are in German.

## Install

1. Close Nuclear Option and check that BepInEx 5 Mono is installed.
2. Extract the mod package into the game directory. The plugin belongs at `BepInEx/plugins/DroneWarfare/DroneWarfare.dll`. Keep just one copy. Back up any previous DLL outside the plugins folder.
3. Launch the game. Check for **Drone Warfare 2.0** in the BepInEx log. Press **Ctrl+F10** from the main menu to start practice.

The public build creates original low-poly models at runtime. Optional private DWM files are discovered alongside the DLL under `Private/`. No game assets or third-party models are distributed here. To uninstall, close the game and move the DroneWarfare directory out of plugins.

## Practice

| Key | Action |
| --- | --- |
| Ctrl+F10 | Enter or leave the circuit in the main menu or a paused single-player session |
| W / S | Accelerate or slow down. The quad can reverse and hover |
| A / D | Turn |
| Q / E | Descend or climb |
| C | Toggle first-person and chase cameras |
| Tab | Cycle FPV, Chaklun and LongRange. Resets the course |
| H | Switch between the rotating model viewer and the circuit |
| Space / R / Esc | Pause the trainer, reset, or leave |

Fly through the orange gates in order. The quad responds quickly, Chaklun banks into turns and LongRange carries speed through wider turns. The trainer uses arcade movement and a size-dependent checkpoint radius. Buildings are scenery. The turntable normalizes the size for inspection.

## Single-player missions

| Key | Action |
| --- | --- |
| Ctrl+F9 | Toggle scan lines and a frame over the native HUD. Recognizes the Q-4D Hammerhead. |
| Ctrl+F7 | Show or hide the operations panel |
| Ctrl+F5 | With the panel open, select a model |
| Ctrl+F4 | Apply that model to a compatible allied AI aircraft |
| Ctrl+F6 | Request a new AI aircraft from the displayed base. **Consumes one aircraft from mission inventory.** |
| Ctrl+F8 | Toggle a separate two-team station exercise near a friendly airbase |

The panel prioritizes vertical-capable aircraft for FPV, conventional fixed-wing aircraft for Chaklun and the Q-4D for LongRange. Availability and mission supply constrain the choice. If a delayed spawn cannot be matched after 60 game seconds, the original plane remains in the mission. There is no automatic retry.

Editor convention for AI aircraft names: `DW_FPV_01`, `DW_Chaklun_02`, `DW_LongRange_03`. Three aircraft can have a model assigned at a time across both factions. The original renderer is restored when the mod releases the aircraft.

Mission aircraft keep the underlying type, flight physics, collision geometry, weapons, AI and signature. Visuals are sized relative to that host. The player flies the regular mission aircraft with the optional overlay. Independent drone controls are confined to the trainer. The station exercise has its own points, AI flights and cargo animations. It does not damage mission units. No multiplayer support.

## Build and verification

Run `./Build.ps1 -Game 'D:\SteamLibrary\steamapps\common\Nuclear Option'` from PowerShell with a local game installation and BepInEx 5. The script runs the standalone checks, then compiles against your own assemblies using the Windows .NET Framework compiler. The Unity check in TestMissions is a separate development-only plugin. See [test notes](docs/TEST_REPORT.md) for limitations.

This is an unofficial community project.
