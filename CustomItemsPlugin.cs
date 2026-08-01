using System;
using System.IO;
using Il2Cpp;
using MelonLoader;
using MelonLoader.Utils;
using POGContentLib.Core;
using POGContentLib.Items;
using UnityEngine;

[assembly: MelonInfo(typeof(POGMods.CustomItems.CustomItemsMelon), "POG Custom Items", "2.0.0", "largo", "")]

namespace POGMods.CustomItems
{
    // Demonstration pack for POGContentLib. Its job is to be READ: every item here exists to show one
    // way of building content, with the reasoning in comments rather than in a separate tutorial that
    // drifts out of date. If you are writing your own pack, copy this project and replace the items.
    //
    // Before this rewrite POGCustomItems was itself a miniature framework — its own prefab registrar,
    // localization and visual code, all of which POGContentLib now owns. That version is archived at
    // archive/legacy_source/POGCustomItems_pre_contentlib/ (and in this folder's own git history).

    internal static class ItemIds
    {
        internal const string Mod = "POGCustomItems";
        internal const string EmberLantern = "EmberLantern";
    }

    internal static class Assets
    {
        /// <summary>Folder this mod ships its models in, under the game's UserData.</summary>
        private const string FolderName = "POGCustomItems";

        /// <summary>
        /// Absolute path to a shipped asset. Resolved through MelonEnvironment rather than a relative
        /// path, because the working directory is not guaranteed to be the game folder.
        /// </summary>
        internal static string Path(string fileName)
        {
            string root;
            try { root = MelonEnvironment.UserDataDirectory; }
            catch { root = "UserData"; }
            return System.IO.Path.Combine(root, FolderName, fileName);
        }
    }

    internal static class ItemRegistration
    {
        /// <summary>Warm amber, the colour of a coal that has not gone out.</summary>
        private static readonly Color Ember = new Color(1.0f, 0.45f, 0.12f, 1f);

        internal static void RegisterAll()
        {
            string model = Assets.Path("SM_Item_EmberLantern.obj");
            if (!File.Exists(model))
                MelonLogger.Warning($"[CustomItems] Model missing: {model} — the lantern will fall back to " +
                                    "its shell mesh. Ship the .obj and .mtl together.");

            // ── Ember Lantern ──────────────────────────────────────────────────────────────────
            // Tier: a fully custom model, loaded from an OBJ at runtime. No AssetBundle and no Unity
            // editor — a mesh is vertices, normals, UVs and indices, all of which the engine accepts
            // directly, and the materials are built on the game's own HDRP/Lit. An AssetBundle is only
            // needed for data the Unity editor authors: rigs, animation clips, inspector-configured
            // particle systems, custom shaders.
            //
            // Model source (Blender generator script + exports): ModSource/_assets/EmberLantern/.
            Content.Items.Register(new ModItemDefinition
            {
                ModId = ItemIds.Mod,
                ContentId = ItemIds.EmberLantern,
                ShellKind = ShellFactory.ItemShellKind.Diamond,

                Visual = ItemVisual.Obj(model),

                DisplayName = "Ember Lantern",
                DisplayDescription = "A forged lantern with a coal that never quite dies.",
                TooltipKey = "MOD/EmberLantern",
                TooltipDescriptionKey = "MOD/EmberLantern_Desc",
                IconSpriteName = "UI_HUD_SpeakingStone",

                ItemType = ItemType.Item,
                GoldValue = 90,
                ShopCost = 140,
                Consumable = false,
                MaxUses = 0,

                // Iron and glass in one hand: not a big item, but you feel it.
                PickupStaminaPenalty = 2f,
                MovementFactorWhenHeld = 0.97f,

                Capabilities =
                {
                    // MaterialFilter is the point of this line. The model has three materials, and
                    // without a filter the glow would light the iron frame and the brass collars along
                    // with the shade. The name matches what the material is called in the source file.
                    new GlowCapability
                    {
                        Colour = Ember,
                        Intensity = 2.5f,
                        MaterialFilter = "Ember",
                    },
                },
            });
        }
    }

    public class CustomItemsMelon : MelonMod
    {
        public override void OnInitializeMelon()
        {
            try
            {
                ItemRegistration.RegisterAll();
                MelonLogger.Msg("POG Custom Items 2.0.0 loaded (demonstration pack on POGContentLib).");
            }
            catch (Exception ex)
            {
                // A content pack must never take the framework down with it: POGContentLib serves every
                // other pack in the load order.
                MelonLogger.Error($"[CustomItems] Registration failed: {ex}");
            }
        }
    }
}
