# Stationeers Example Mod

BepInEx / [StationeersLaunchPad](https://github.com/StationeersLaunchPad/StationeersLaunchPad) mod template for Stationeers (`net48`, `Krafs.Publicizer`, `LaunchPadBooster`).

Based on [stationeers-example-mod](https://github.com/aproposmath/stationeers-example-mod) by [aproposmath](https://github.com/aproposmath).

## Quickstart

1. Set `ModID`, `AssemblyName`, and `Description` in `ExampleMod.props`.
2. Update `About/About.xml`.
3. Build, test, and deploy:
   ```bash
   ./build.sh
   ```
   Compiles in `Release`, runs any `tests/**/*.csproj` suites (`--test-only` / `--no-test`), and replaces the deployed `.dll` atomically (`.tmp` + `mv -f`) so Mono's `mmap` does not break on live reload.

## Assets

- `Assets/Raw/`: Dumped game assets (gitignored).
- `Assets/Source/`: Editable sources (`.blend`, `.fbx`, unedited audio, layered textures).
- `Assets/Build/`: Runtime assets (`.glb.gz`/`.glb`, `.dds.gz`/`.dds`/`.png`, `.wav`).

```bash
./build.sh --dump ItemSprayGun                 # Dump prefab (.blend + textures) and audio to Assets/Raw/
./build.sh --dump "Breath*" --dump-type audio  # Dump matching AudioClips to Assets/Raw/Audio/
./build.sh --assets                            # Convert Assets/Source/ -> Assets/Build/, compile, test, and deploy
./build.sh --assets-only                       # Convert Assets/Source/ -> Assets/Build/ only
```

Files under `Assets/Build/` auto-embed into the DLL as `<AssemblyName>.Assets.<RelativePath>` and load at runtime via `Stationeers.PrefabKit.EmbeddedAssetPack` (no Unity Editor required). Pass `--pcm-audio` to encode `.wav` files as 16-bit PCM instead of IMA-ADPCM.

## Stationeers Gotchas

- **SaveData**: Register every `*SaveData` subclass with `BoosterMod.AddSaveDataType<T>()` in `Awake()`, or `XmlSerializer` throws mid-save and truncates `world.xml`.
- **Multiplayer**: Use `LaunchPadBooster` (`Networking.Required`, `IVersionValidator`, `IJoinPrefixSerializer`, `INetworkMessage`, `INetworkRPC`) instead of patching `WorldManager.SerializeOnJoin`.
- **Headless servers**: Guard visuals, materials, thumbnails, UI, and audio with `if (GameManager.IsBatchMode) return;`.
- **Threading**: Power, atmospherics, IC10, and sensor callbacks can run off the main thread. Set `volatile` flags there and apply Unity calls in `Update()`.
- **World reloads**: Reset session state in `WorldManager.ClearWorld` and static prefab/material caches in `Prefab.Clear`.
- **UI**: Qualify `UnityEngine.UI.Mask` (collides with `Assets.Scripts.Mask`).

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). AI tools are used for C# coding assistance only; design, review, and in-game testing are human-led. No AI-generated art, models, or audio.

## Credits & Licence

[MIT License](LICENSE). Based on [stationeers-example-mod](https://github.com/aproposmath/stationeers-example-mod) by [aproposmath](https://github.com/aproposmath).
