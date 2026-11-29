// Copyright (c) 2026 Aelita Styles
// Based on stationeers-example-mod by aproposmath (https://github.com/aproposmath/stationeers-example-mod)
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Objects;
using HarmonyLib;

namespace ExampleMod;

// Add Harmony patches here.
// Notes for Stationeers mods:
// - Guard client-only visuals, materials, thumbnails, audio, and UI with `if (GameManager.IsBatchMode) return;`
//   so headless dedicated servers stay clean.
// - Clear per-session / server-override static state in `WorldManager.ClearWorld`.
// - Clear any static prefab or material caches in `Prefab.Clear` so reloading a world never holds destroyed Unity objects.
// - Simulation callbacks (power, atmospherics, IC10, occupancy sensors) can run off the main thread:
//   never touch UnityEngine objects (Transform, Material, Renderer, GetComponent) there; set a volatile flag and apply in Update().
internal static class Patches {
	[HarmonyPatch(typeof(WorldManager), nameof(WorldManager.ClearWorld))]
	private static class ClearWorldPatch {
		[HarmonyPostfix]
		private static void Postfix() {
			// Reset per-world / server-synced session state here.
		}
	}

	[HarmonyPatch(typeof(Prefab), nameof(Prefab.Clear))]
	private static class PrefabClearPatch {
		[HarmonyPostfix]
		private static void Postfix() {
			// Reset static prefab/material caches here.
		}
	}
}
