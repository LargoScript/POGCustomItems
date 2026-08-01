# POGCustomItems — Roadmap

The pack's goal is coverage: every tier POGContentLib offers should have one item here that exercises
it and can be looked at in game. A tier with no item in this pack is a tier nobody has actually run.

## Done (2.0.0)

- [x] Rewritten as a demonstration pack on POGContentLib; the old in-house framework is archived
      (`archive/legacy_source/POGCustomItems_pre_contentlib/`).
- [x] **Ember Lantern** — custom OBJ mesh loaded at runtime, three materials, glow restricted to the
      shade via `GlowCapability.MaterialFilter`.
- [x] Assets resolved through `MelonEnvironment.UserDataDirectory`, with a warning and a graceful
      fallback to the shell mesh when a model is missing.
- [x] No Harmony patches and no IL2CPP type injection in the pack itself.

## Next

- [ ] **Confirm the lantern in game** — spawn it with POGSpawner and check the model, its scale and
      orientation, and that only the shade glows. Everything below is worth less until this passes.
- [ ] A **PNG icon** for the lantern instead of borrowing `UI_HUD_SpeakingStone`, exercising
      `ItemVisual.Png` alongside a custom mesh.
- [ ] An item with a **use handler** and `SpawnOnConsume`, so the pack covers behaviour as well as
      appearance (POGCustomStones covers this today; the demonstration pack should stand alone).
- [ ] An item demonstrating **natural loot placement** (`LootPlacement`) rather than spawner-only
      appearance.
- [ ] An **AssetBundle-tier** item once Milestone 0.2 in POGContentLib's roadmap passes — the same
      lantern is the natural candidate, so the two tiers can be compared side by side.

## Ideas

- [ ] A **textured** model, to measure what the loose-PNG path costs against a bundle's compressed
      textures with mipmaps.
- [ ] A multi-part item where the OBJ tier's limits actually bite (no editor-authored particles), as an
      honest demonstration of when to reach for a bundle instead.

## Known limits

Inherited from the framework, not from this pack:

- Templates are built with a retry after scene load and need their shell prefab in memory.
- Spawning and consuming are host-side.
- `ForceSamePrefabs = true` means every player needs the same packs installed; POGContentLib's parity
  layer reports mismatches.
