# Granny AI Mod — Agent Instructions

## Architecture
- `mod/`: C# MelonLoader mod for Granny (IL2CPP x64, target `net6.0`).
- `brain/`: Python server for AI logic (communicates with C# mod over localhost).
- `docs/game_classes/`: Dumped class signatures from dnSpy.
- `assets/`: Custom textures/audio copied to `$(GrannyDir)\UserData\SmartGranny\`.

## Modding Rules
- All game scripts are in the `Il2Cpp` namespace (e.g., `Il2Cpp.EnemyAIGranny`, `Il2Cpp.GrannyHear`).
- Always check `docs/game_classes/` for exact field/method names before writing code; never guess signatures.
- Use `HarmonyLib` (`[HarmonyPatch]`) to hook game methods.
- Build and auto-copy the DLL to the game folder with: `dotnet build mod/`
- Never commit `LocalConfig.props` or game binaries.
