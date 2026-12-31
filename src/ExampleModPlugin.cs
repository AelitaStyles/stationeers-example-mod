// Copyright (c) 2026 Aelita Styles
// Based on stationeers-example-mod by aproposmath (https://github.com/aproposmath/stationeers-example-mod)
// SPDX-License-Identifier: MIT

using System;
using System.Globalization;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using LaunchPadBooster;
using Stationeers.ModKit;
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
	/// <summary>BepInEx and StationeersLaunchPad plugin GUID.</summary>
	public const string PluginGuid = ThisAssembly.ModInfo.AssemblyGuid;
	/// <summary>Display name and assembly name for the mod.</summary>
	public const string PluginName = ThisAssembly.ModInfo.AssemblyName;
	/// <summary>Four-part numeric version generated from git tags.</summary>
	public const string PluginVersion = ThisAssembly.ModInfo.Version;
	/// <summary>Full <c>git describe</c> version string embedded at build time.</summary>
	public const string PluginVersionGit = ThisAssembly.ModInfo.VersionGit;
	/// <summary>ISO-8601 build timestamp converted to local time.</summary>
	public static readonly string PluginBuildTime =
		ThingLifetime.ParseBuildTime(ThisAssembly.ModInfo.BuiltTime)
			.ToLocalTime()
			.ToString("o", CultureInfo.InvariantCulture);

	/// <summary>BepInEx log source bound during <see cref="Awake"/>.</summary>
	internal static ManualLogSource Log { get; private set; }
	/// <summary>LaunchPadBooster mod handle for SaveData and multiplayer networking.</summary>
	internal static Mod BoosterMod { get; private set; }
	/// <summary>Active Harmony instance owning this mod's patches.</summary>
	internal static Harmony HarmonyInstance { get; private set; }
	/// <summary>Shared lifecycle registry for world, prefab, and shutdown teardown callbacks.</summary>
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
			// Register custom SaveData types via BoosterMod.AddSaveDataType<T>() and configure
			// BoosterMod.Networking (Required, VersionValidator, JoinPrefixSerializer, messages, RPCs) here.

			Lifecycle.Clear();
			// Register per-world, prefab, and shutdown teardown callbacks on Lifecycle here
			// (OnPrefabsLoaded, OnClearWorld, OnClearPrefabs, OnShutdown).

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
		Logger.LogInfo($"OnDestroy (Version: {PluginVersionGit})");
		Lifecycle.RunShutdown(ex => Logger.LogError($"Error during OnDestroy: {ex}"));
		Lifecycle.Clear();
		HarmonyInstance?.UnpatchSelf();
		HarmonyInstance = null;
		BoosterMod = null;
	}
}
