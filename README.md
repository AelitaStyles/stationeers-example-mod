# Stationeers Example Mod

Code-only BepInEx / [StationeersLaunchPad](https://github.com/StationeersLaunchPad/StationeersLaunchPad) mod template for Stationeers (`net48`, `Krafs.Publicizer`, `LaunchPadBooster`).

Based on [stationeers-example-mod](https://github.com/aproposmath/stationeers-example-mod) by [aproposmath](https://github.com/aproposmath), updated with lessons learned from Signage, Sprayer MkII, and Stationeers UI Kit.

## Quickstart

1. Update `ModID`, `AssemblyName`, and `Description` in `Main.props`.
2. Update `About/About.xml` (`Name`, `Author`, `Version`, `Description`, `ChangeLog`).
3. Build and deploy:
   ```bash
   ./deploy.sh
   ```
   `deploy.sh` builds in `Release` mode and atomically replaces the mod `.dll` (`.tmp` + `mv -f`) so redeploying while Stationeers is running does not corrupt Mono's `mmap`'d assembly.

## Key Stationeers Gotchas

- **Custom SaveData**: Every custom `*SaveData` subclass *must* be registered via `BoosterMod.AddSaveDataType<T>()` in `Awake()`, or `XmlSerializer` will throw mid-save and truncate `world.xml`.
- **Multiplayer**: Use `LaunchPadBooster` (`Networking.Required`, `IVersionValidator`, `IJoinPrefixSerializer`, `INetworkMessage`, `INetworkRPC`) instead of patching `WorldManager.SerializeOnJoin` directly.
- **Dedicated / headless servers**: Guard visuals, materials, thumbnails, UI, and audio with `if (GameManager.IsBatchMode) return;`.
- **Thread safety**: Power, atmospherics, IC10, and sensor callbacks can run off the Unity main thread. Never call `GetComponent` or touch Unity objects there; set `volatile` fields/flags and apply them in `Update()`.
- **World reloads**: Reset per-session state in `WorldManager.ClearWorld` and static prefab/material caches in `Prefab.Clear`.
- **UI**: Always fully qualify `UnityEngine.UI.Mask` (collides with `Assets.Scripts.Mask`).

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). AI tools are used for C# coding assistance only; design, review, and in-game testing are human-led. No AI-generated art, models, or audio.

## Credits & Licence

[MIT License](LICENSE). Based on [stationeers-example-mod](https://github.com/aproposmath/stationeers-example-mod) by [aproposmath](https://github.com/aproposmath).
