# NOMissionDumper

BepInEx plugin for [Nuclear Option](https://store.steampowered.com/app/2168680/Nuclear_Option/) that dumps every built-in mission to disk as `.json` — byte-exact, exactly as the game ships them.

## Why this exists

Built-in missions (Escalation, Altercation, Confrontation, the 01–14 scenarios, the tutorials, etc.) **are not loose files** in the install folder. Unity packs them into `resources.assets` as `TextAsset`s, and the game loads them at runtime via `Resources.LoadAll<TextAsset>("Missions")` (see decompiled `MissionGroup.cs`).

Two ways to get the JSON:

1. **UABEA / AssetStudio** — extract from `resources.assets` manually.
2. **This plugin** — drop the dll in `BepInEx/plugins`, launch the game once, all missions appear on disk.

The plugin reads via the same path the game does and writes `TextAsset.text` straight to disk, so the result is **bit-identical to the embedded asset**. Specifically:

- **No `JsonUtility` round-trip** — the mission editor's "Save As" re-serializes through `JsonUtility.ToJson(mission, prettyPrint: true)`, which changes field order, float precision, and adds/removes default-value fields.
- **No `MissionVersionUpgrade.Upgrade()`** — loading a mission in the editor triggers automatic version upgrade (V1→V2 conversion etc.). The dump skips this entirely.

If you want the *exact* file the game ships, you want this. If you just want a working copy to edit, "Save As" in the mission editor is fine.

## Install

1. Make sure you have **BepInEx 5.x** installed for Nuclear Option.
2. Download `NOMissionDumper.dll` from [Releases](../../releases).
3. Drop it into `<Nuclear Option install>\BepInEx\plugins\`.
4. Launch the game.

## Output

The plugin runs once at startup and writes to:
```
<Nuclear Option install>\BepInEx\dumped_missions\
├── DefaultMission\         (Free Flight missions — 2)
├── Tutorials\              (Tutorial missions — 5)
└── Missions\               (Main missions — 31)
```

Each folder contains one `.json` per mission, named exactly as the in-game name.

Check `BepInEx/LogOutput.log` to confirm — you should see:
```
[Info   :NOMissionDumper] NOMissionDumper v1.0.0 loaded
[Info   :NOMissionDumper] Dumping to: ...\dumped_missions
[Info   :NOMissionDumper]   [DefaultMission] dumped 2 files
[Info   :NOMissionDumper]   [Tutorials] dumped 5 files
[Info   :NOMissionDumper]   [Missions] dumped 31 files
[Info   :NOMissionDumper] Done. Dumped 38 mission files total.
```

## Scope

This plugin dumps **only built-in missions** (the ones packed into `resources.assets`). For other kinds of missions:

| Mission group | Where to find them |
|---|---|
| **Built-in** (Escalation, 01–14, tutorials, …) | Use this plugin |
| **User missions** | Already on disk: `%USERPROFILE%\AppData\LocalLow\Shockfront\NuclearOption\Missions\<name>\<name>.json` |
| **Workshop missions** | Already on disk in your Steam Workshop folder (path varies) |
| **Temp / Editor missions** | Also already on disk under `LocalLow\Shockfront\NuclearOption\` |

So if you're trying to dump *any specific mission* that isn't in the built-in list — chances are you don't need this plugin at all, the JSON is already on disk under one of the paths above.

## Build from source

```sh
git clone https://github.com/9138noms/NOMissionDumper
cd NOMissionDumper
dotnet build -c Release
# output: bin/Release/net472/NOMissionDumper.dll
```

`NOMissionDumper.csproj` hard-codes the path to `Assembly-CSharp.dll`, `UnityEngine.dll` etc. via `<HintPath>` pointing to the default Steam install. Adjust if your install lives elsewhere.

## Related

- Mission analysis using the dumped data: https://github.com/9138noms/no-mission-analysis
- BepInPlugin ID: `com.noms.missiondumper`

## License

CC0 / public domain. Mission data is © Shockfront Studios.
