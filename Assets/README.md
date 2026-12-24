# Assets

- `Assets/Raw/`: Dumped game assets (gitignored). Populated by `./build.sh --dump <pattern>` (`.blend` prefabs + textures, `.wav` audio).
- `Assets/Source/`: Editable sources (`.blend`, `.fbx`, DAW projects, unedited audio, layered textures).
- `Assets/Build/`: Runtime assets built by `./build.sh --assets` (`.glb.gz`/`.glb`, `.dds.gz`/`.dds`/`.png`, `.wav`). Subfolders map directly to embedded resource paths (`Assets/Build/Audio/click.wav` -> `<AssemblyName>.Assets.Audio.click.wav`) and load via `EmbeddedAssetPack`.
