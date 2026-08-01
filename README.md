# POGCustomItems

**Demonstration pack for [POGContentLib](../POGContentLib/README.md).** It ships real, playable items
whose purpose is to be read: each one shows a different way of building content, with the reasoning in
the source comments rather than in a tutorial that drifts out of date.

Copy this project as the starting point for your own pack.

**Version:** 2.0.0 · **Namespace:** `POGMods.CustomItems` · **Assembly:** `POGCustomItems.dll`

> **This used to be a framework.** Before 2.0 POGCustomItems carried its own prefab registrar,
> localization, visuals and spawner — all of which POGContentLib now owns, and owns better (parity
> checking, deterministic network ids, capabilities). The old source is archived at
> `archive/legacy_source/POGCustomItems_pre_contentlib/` and in this folder's git history. Nothing
> depends on the old API any more.

## Contents

| Item | Demonstrates |
|---|---|
| **Ember Lantern** | A fully custom model loaded from an OBJ at runtime — no AssetBundle, no Unity editor. Multi-material mesh with the glow restricted to one material. |

More items will be added as the framework's tiers are proven; see [ROADMAP.md](ROADMAP.md).

## Install

1. [MelonLoader](https://melonwiki.xyz/) for Pit of Goblin.
2. `POGCustomItems.dll` and `POGContentLib.dll` into `Mods/`.
3. `UserData/POGCustomItems/` with `SM_Item_EmberLantern.obj` **and** `.mtl` — the loader reads the
   `mtllib` reference next to the model, so the two files must travel together.

**Multiplayer:** the game runs with `ForceSamePrefabs = true`, so every player in a session needs the
same content packs installed. POGContentLib's parity layer reports mismatches instead of letting the
join fail silently.

## The Ember Lantern

A forged lantern whose shade holds a coal that never quite dies. Not consumable, worth 90 gold, sells
for 140 — a treasure you carry out rather than a tool you spend.

Model source, including the Blender generator script that produces it, is in
[`_assets/EmberLantern/`](../_assets/EmberLantern/README.md).

Two things in [CustomItemsPlugin.cs](CustomItemsPlugin.cs) are worth copying:

**`ItemVisual.Obj(path)`** — the custom-mesh tier. A mesh is vertices, normals, UVs and triangle
indices, and the engine takes those directly at runtime; materials are built on the game's own
`HDRP/Lit` from the `.mtl`. An AssetBundle (and with it Unity 2022.3.62f2 exactly) is only needed for
data the Unity **editor** authors: rigs, animation clips, inspector-configured particle systems,
custom shaders. See [CUSTOM_ASSETS.md](../POGContentLib/CUSTOM_ASSETS.md) for the full comparison.

**`GlowCapability.MaterialFilter`** — the lantern has three materials, and an unfiltered glow would
light the iron frame and the brass collars along with the shade. The filter matches the material name
from the source file. On a single-material reskin you can leave it null.

## Asset paths

Assets resolve through `MelonEnvironment.UserDataDirectory`, not a path relative to the process
working directory — that is not guaranteed to be the game folder. If a model is missing the mod logs a
warning and the item falls back to its shell mesh rather than failing to register.

## Verifying a model

Add this to `UserData/pog_probe.txt` and read `MelonLoader/Latest.log` after launching:

```
obj:UserData/POGCustomItems/SM_Item_EmberLantern.obj
```

It reports vertex and submesh counts and the HDRP properties that actually landed on each material —
useful for telling "the file did not parse" apart from "the material looks wrong".

## Dependencies

| Dependency | Why |
|---|---|
| MelonLoader | Mod loading |
| POGContentLib | Everything: item registration, network identity, visuals, capabilities |

The pack itself patches nothing and injects no IL2CPP types. That is deliberate — a Harmony patch in a
content pack is a patch every other mod's patches on that method have to compile alongside, and one
bad patch takes the whole batch down. Behaviour belongs in use handlers and capabilities.
