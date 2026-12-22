# 2.0.0 pre-release verification

Tested on Windows with Nuclear Option build 27560655 and BepInEx 5 Mono.

* Standalone checks passed (64 assertions). Run Build.ps1 with -Game pointing to a local installation.
* In an isolated game copy, a development plugin instantiated inactive copies of all 16 aircraft prefabs, applied the visual replacements in rotation and checked renderer restoration after reset. Both the optional local model set and the built-in models passed.
* The same test called the trainer directly and rendered the three hangar views and both flight cameras using Unity. These are offscreen trainer frames, not captures of a mission.
* A Unity PlayerPrefsException prevented the isolated game from leaving Loading. Menu shortcuts, input during gameplay, mission spawns, AI behavior and the FPV overlay on the live Q-4D HUD still need a normal single-player session.

For development only, compile TestMissions/UnityCheck.cs as a separate library with the plugin references plus DroneWarfare.dll, UnityEngine.ImageConversionModule.dll and UnityEngine.ScreenCaptureModule.dll. Use an isolated copy with -dwSmoke. The check writes smoke-result.txt and PNGs and exits the application. Check the log and images as well as the renderer test result. Never distribute the test plugin.
