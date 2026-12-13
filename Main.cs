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
using StationeersMods.Interface;

namespace ExampleMod;

/// <summary>
/// BepInEx and StationeersLaunchPad entry point for the mod.
/// </summary>
[StationeersMod(PluginGuid, PluginName, PluginVersion)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class ExampleModPlugin : BaseUnityPlugin {
	public const string PluginGuid = ThisAssembly.ModInfo.AssemblyGuid;
	public const string PluginName = ThisAssembly.ModInfo.AssemblyName;
	public const string PluginVersion = ThisAssembly.ModInfo.Version;
	public const string PluginVersionGit = ThisAssembly.ModInfo.VersionGit;
	public static readonly string PluginBuildTime =
		DateTime.Parse(ThisAssembly.ModInfo.BuiltTime, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
			.ToLocalTime()
			.ToString("o", CultureInfo.InvariantCulture);

	internal static ManualLogSource Log { get; private set; }
	internal static Mod BoosterMod { get; private set; }
	internal static Harmony HarmonyInstance { get; private set; }

	/// <summary>
	/// Initialises LaunchPadBooster registration and applies Harmony patches.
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
			// BoosterMod.Networking.VersionValidator = new MajorMinorVersionValidator();
			// BoosterMod.Networking.JoinPrefixSerializer = new MyJoinSerializer();
			// BoosterMod.Networking.RegisterMessage<MyNetworkMessage>();
			// BoosterMod.Networking.RegisterRPC<MyNetworkRpc>();

			HarmonyInstance = new Harmony(PluginGuid);
			HarmonyInstance.PatchAll();
		} catch (Exception ex) {
			Log.LogError($"Error during Awake: {ex}");
		}
	}

	/// <summary>
	/// Removes Harmony patches when the plugin unloads.
	/// </summary>
	private void OnDestroy() {
		Log.LogInfo($"OnDestroy (Version: {PluginVersionGit})");
		HarmonyInstance?.UnpatchSelf();
		HarmonyInstance = null;
	}

	/// <summary>
	/// Accepts multiplayer peers with a matching Major.Minor version so patch releases interoperate.
	/// </summary>
	internal sealed class MajorMinorVersionValidator : IVersionValidator {
		/// <summary>
		/// Returns true if <paramref name="remoteVersion"/> matches the local Major.Minor version.
		/// </summary>
		public bool ValidateVersion(string remoteVersion) {
			if (TryParseMajorMinor(PluginVersion, out var localMajor, out var localMinor)
				&& TryParseMajorMinor(remoteVersion, out var remoteMajor, out var remoteMinor)) {
				return localMajor == remoteMajor && localMinor == remoteMinor;
			}
			return string.Equals(PluginVersion, remoteVersion, StringComparison.Ordinal);
		}

		/// <summary>
		/// Parses the leading Major.Minor numbers from a version string, ignoring pre-release suffixes.
		/// </summary>
		private static bool TryParseMajorMinor(string versionString, out int major, out int minor) {
			major = 0;
			minor = 0;
			if (string.IsNullOrWhiteSpace(versionString)) return false;

			var cut = versionString.IndexOfAny(new[] { '-', '+' });
			var core = cut >= 0 ? versionString.Substring(0, cut) : versionString;
			if (!Version.TryParse(core, out var parsed)) return false;

			major = parsed.Major;
			minor = parsed.Minor;
			return true;
		}
	}
}
