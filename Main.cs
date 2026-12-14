// Copyright (c) 2026 Aelita Styles
// Based on stationeers-example-mod by aproposmath (https://github.com/aproposmath/stationeers-example-mod)
// SPDX-License-Identifier: MIT

using System;
using System.Globalization;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using LaunchPadBooster;
using LaunchPadBooster.Networking;
using Stationeers.ModKit;
using Stationeers.ModKit.Networking;
using StationeersMods.Interface;

namespace ExampleMod;

/// <summary>
/// BepInEx and StationeersLaunchPad entry point for the mod.
/// </summary>
/// <remarks>
/// Guard visuals, materials, thumbnails, audio, and UI with <c>GameManager.IsBatchMode</c> for headless servers.
/// Simulation callbacks (power, atmospherics, IC10, sensors) can run off the main thread; set volatile flags there
/// and apply Unity calls in <c>Update()</c>.
/// </remarks>
[StationeersMod(PluginGuid, PluginName, PluginVersion)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class ExampleModPlugin : BaseUnityPlugin {
	public const string PluginGuid = ThisAssembly.ModInfo.AssemblyGuid;
	public const string PluginName = ThisAssembly.ModInfo.AssemblyName;
	public const string PluginVersion = ThisAssembly.ModInfo.Version;
	public const string PluginVersionGit = ThisAssembly.ModInfo.VersionGit;
	public static readonly string PluginBuildTime =
		ThingLifetime.ParseBuildTime(ThisAssembly.ModInfo.BuiltTime)
			.ToLocalTime()
			.ToString("o", CultureInfo.InvariantCulture);

	internal static ManualLogSource Log { get; private set; }
	internal static Mod BoosterMod { get; private set; }
	internal static Harmony HarmonyInstance { get; private set; }
	internal static ModLifecycle Lifecycle { get; } = new();

	/// <summary>
	/// Initialises LaunchPadBooster registration, lifecycle hooks, and Harmony patches.
	/// </summary>
	private void Awake() {
		Log = Logger;

		try {
			Log.LogInfo(
				$"Awake (Guid: {PluginGuid}, Version: {PluginVersionGit}, BuildTime: {PluginBuildTime})"
			);

			BoosterMod = new Mod(PluginGuid, PluginVersion);
			// Register custom SaveData types and multiplayer networking here:
			// BoosterMod.AddSaveDataType<MySaveData>();
			// BoosterMod.Networking.Required = true;
			// BoosterMod.Networking.VersionValidator = VersionValidators.SameMinor(BoosterMod);
			// BoosterMod.Networking.JoinPrefixSerializer = new MyJoinSerializer();
			// BoosterMod.Networking.RegisterMessage<MyNetworkMessage>();
			// BoosterMod.Networking.RegisterRPC<MyNetworkRpc>();

			Lifecycle.Clear();
			// Register per-world, prefab, and shutdown teardown callbacks here:
			// Lifecycle.OnPrefabsLoaded(MyPrefabs.Register);
			// Lifecycle.OnClearWorld(MySessionState.Reset);
			// Lifecycle.OnClearPrefabs(MyPrefabs.Reset);
			// Lifecycle.OnShutdown(MyConfig.Reset);

			HarmonyInstance = new Harmony(PluginGuid);
			HarmonyInstance.PatchAll();
			Lifecycle.Patch(HarmonyInstance, ex => Log?.LogError($"Error during lifecycle callback: {ex}"));
		} catch (Exception ex) {
			Log.LogError($"Error during Awake: {ex}");
		}
	}

	/// <summary>
	/// Runs shutdown callbacks and removes Harmony patches when the plugin unloads.
	/// </summary>
	private void OnDestroy() {
		Log.LogInfo($"OnDestroy (Version: {PluginVersionGit})");
		Lifecycle.RunShutdown(ex => Log?.LogError($"Error during OnDestroy: {ex}"));
		Lifecycle.Clear();
		HarmonyInstance?.UnpatchSelf();
		HarmonyInstance = null;
	}
}
