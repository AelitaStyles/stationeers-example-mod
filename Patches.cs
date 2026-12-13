// Copyright (c) 2026 Aelita Styles
// Based on stationeers-example-mod by aproposmath (https://github.com/aproposmath/stationeers-example-mod)
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Objects;
using HarmonyLib;

namespace ExampleMod;

/// <summary>
/// Harmony lifecycle patches for resetting per-world state and prefab caches.
/// </summary>
/// <remarks>
/// Guard visuals, materials, thumbnails, audio, and UI with <c>GameManager.IsBatchMode</c> for headless servers.
/// Simulation callbacks (power, atmospherics, IC10, sensors) can run off the main thread; set volatile flags there
/// and apply Unity calls in <c>Update()</c>.
/// </remarks>
internal static class Patches {
	/// <summary>
	/// Resets per-world and server-synced session state when leaving a world.
	/// </summary>
	[HarmonyPatch(typeof(WorldManager), nameof(WorldManager.ClearWorld))]
	private static class ClearWorldPatch {
		/// <summary>
		/// Runs after <see cref="WorldManager.ClearWorld"/> to clear session state.
		/// </summary>
		[HarmonyPostfix]
		private static void Postfix() {
			// Reset per-world / server-synced session state here.
		}
	}

	/// <summary>
	/// Resets static prefab and material caches before Unity destroys world prefabs.
	/// </summary>
	[HarmonyPatch(typeof(Prefab), nameof(Prefab.Clear))]
	private static class PrefabClearPatch {
		/// <summary>
		/// Runs after <see cref="Prefab.Clear"/> to drop references to destroyed Unity objects.
		/// </summary>
		[HarmonyPostfix]
		private static void Postfix() {
			// Reset static prefab/material caches here.
		}
	}
}
