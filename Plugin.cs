using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using PotionCraft.LocalizationSystem;
using PotionCraft.ManagersSystem.Potion;
using PotionCraft.ManagersSystem.Potion.Entities;
using PotionCraft.ManagersSystem.RecipeMap;
using PotionCraft.ManagersSystem.TMP;
using PotionCraft.ObjectBased.RecipeMap;
using PotionCraft.ObjectBased.RecipeMap.RecipeMapItem.PotionBaseMapItem;
using PotionCraft.ObjectBased.RecipeMap.RecipeMapObject;
using PotionCraft.ObjectBased.UIElements.Books.RecipeBook;
using PotionCraft.QuestSystem;
using PotionCraft.ScriptableObjects;
using PotionCraft.ScriptableObjects.Potion;
using PotionCraft.Settings;
using PotionCraft.TMPAtlasGenerationSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using TooltipSystem;
using UnityEngine;
using UnityEngine.UIElements;


namespace SoberMod;

[BepInPlugin("ee973db9-78a9-4c1a-a59b-da0262521ecd", "SoberMod", "1.0.0.0")]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    

    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        var harmony = new Harmony("testHarmony");
        harmony.PatchAll();
    }


    [HarmonyPatch(typeof(PotionBase))]
    [HarmonyPatch("GetLocalizedTitleText")]
    public static class PotionBase_GetLocalizedTitleText_Patch
    {
        static void Postfix(ref string __result)
        {
            if (__result == "Wine")
            {
                __result = "Alkahest";
            }
        }
    }

    [HarmonyPatch(typeof(PotionBase))]
    [HarmonyPatch("GetLocalizedDescriptionText")]
    public static class PotionBase_GetLocalizedDescriptionText_Patch
    {
        static void Postfix(ref string __result)
        {
            if (__result == "Regular wine.")
            {
                __result = "Alkahest, the universal solvent";
            }
        }
    }

    [HarmonyPatch(typeof(PotionBase), nameof(PotionBase.GetElementText))]
    public static class PotionBase_GetElementText_Patch
    {
        static void Postfix(ref string __result)
        {
            if (__result == "potion_base_wine")
            {
                __result = "Alkahest";
            }
        }
    }

    [HarmonyPatch(typeof(LocalizedText))]
    [HarmonyPatch("SetText", new[] { typeof(string), typeof(List<string>), typeof(KeyParametersStyle) })]
    public static class NameFix
    {
        static bool Prefix(
            LocalizedText __instance,
            string key,
            List<string> parameters,
            KeyParametersStyle parametersStyle)
        {
            if (key == "Alkahest")
            {
                __instance.Text.text = key;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(QuestRequirementCertainBase), "GetTextKeyParameters")]
    public static class Patch_QuestRequirementCertainBase_GetTextKeyParameters
    {
        static void Postfix(ref List<string> __result)
        {
            // the internal stringValue1 is the potion‐base name

            if (__result.First() == "#potion_base_wine")
            {
                // override the single “Wine” parameter with our text
                __result = new List<string> { "Alkahest" };
            }
        }
    }

    [HarmonyPatch(typeof(PotionBase))]
    [HarmonyPatch("GetElementBackgroundSprite")]
    public static class SpriteChanger
    {
        static bool Prefix(ref Sprite __result, PotionBase __instance)
        {
            if (__instance.GetElementText() == "Alkahest")
            {
                __result = PotionEffect.GetByName("Acid", true, false, PotionEffect.allPotionEffects).icon.GetSprite();
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(PotionBase))]
    [HarmonyPatch("GetTooltipContent")]
    public static class SpriteChanger2
    {
        static Sprite tooltipSprite = null;
        static void Postfix(ref TooltipContent __result, PotionBase __instance)
        {
            if (__instance.GetElementText() == "Alkahest")
            {
                if (tooltipSprite == null)
                {
                    Sprite smallIcon = __instance.solventChangerWindowIconIdleSprite;
                    Texture2D iconCopy = SpriteHelper.MakeReadableCopy(smallIcon);
                    Sprite iconCreated = Sprite.Create(iconCopy, new Rect(0, 0, iconCopy.width, iconCopy.height), new Vector2(0.5f, 0.5f), smallIcon.pixelsPerUnit);
                    Sprite iconClean = SpriteHelper.RemoveBackground(iconCreated, new Color(0, 0, 0), 0.75f, 190, 140, 170);

                    float iconScale = 0.9f;
                    Sprite iconScaled = SpriteHelper.ScaleSprite(iconClean, iconScale);

                    Sprite oldSprite = __result.spriteAboveIngredients;
                    Texture2D oldCopy = SpriteHelper.MakeReadableCopy(oldSprite);
                    Sprite oldCreated = Sprite.Create(oldCopy, new Rect(0, 0, oldCopy.width, oldCopy.height), new Vector2(0.5f, 0.5f), oldSprite.pixelsPerUnit);

                    int offsetx = oldCreated.texture.width / 2 - iconScaled.texture.width / 2 + 2;
                    int offsety = oldCreated.texture.height / 2 - iconScaled.texture.height / 2 + 5;

                    Sprite newEraseSprite = SpriteHelper.CombineSpritesAlpha(oldCreated, iconScaled, offsetx, offsety);
                    Sprite oldClean = SpriteHelper.RemoveBackground(newEraseSprite, new Color(190, 140, 170), 0.65f, 100, 120, 45, 127);

                    Sprite acidSprite = PotionEffect.GetByName("Acid", true, false, PotionEffect.allPotionEffects).icon.GetSprite();
                    Texture2D acidCopy = SpriteHelper.MakeReadableCopy(acidSprite);
                    Sprite acidCreated = Sprite.Create(acidCopy, new Rect(0, 0, acidCopy.width, acidCopy.height), new Vector2(0.5f, 0.5f), acidSprite.pixelsPerUnit);

                    float acidScale = 0.8f;
                    Sprite acidScaled = SpriteHelper.ScaleSprite(acidCreated, acidScale);

                    offsetx = oldClean.texture.width / 2 - acidScaled.texture.width / 2;
                    offsety = oldClean.texture.height / 2 - acidScaled.texture.height / 2 + 8;

                    Sprite newSprite = SpriteHelper.CombineSpritesAlpha(oldClean, acidScaled, offsetx, offsety);

                    tooltipSprite = newSprite;
                }
                __result.spriteAboveIngredients = tooltipSprite;
            }
        }
    }
    
    [HarmonyPatch(typeof(RecipeMapObjectBookmarksController))]
    [HarmonyPatch("UpdateBookmarkVisual")]
    public static class SpriteChanger2af
    {
        static bool Prefix(RecipeMapObjectBookmarksController __instance, int index)
        {
            PotionBase potionBase = __instance.solventBookmarksContent[index];
            if (potionBase.GetElementText() == "Alkahest")
            {
                Sprite acidsprite = PotionEffect.GetByName("Acid", true, false, PotionEffect.allPotionEffects).icon.GetSprite();
                bool isDisabled = __instance.LockedByTutorial || MapStatesManager.MapChangeLock && __instance.currentSolventBookmarkContentIndex != index;
                __instance.bookmarkControllersGroupController.GetBookmarkByIndex(index).SetDisabled(isDisabled);
                Sprite activeBookmarkIcon = isDisabled ? acidsprite : acidsprite;
                Sprite inactiveBookmarkIcon = isDisabled ? acidsprite : acidsprite;
                __instance.bookmarkControllersGroupController.SetBookmarkContent(index, activeBookmarkIcon, inactiveBookmarkIcon);
                AccessTools.Method(__instance.GetType(), "UpdateBookmarkNotificationSprite").Invoke(__instance, new object[] { __instance.bookmarkControllersGroupController.GetBookmarkByIndex(index) }); ;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(RecipeBookRecipeMark), "UpdateIcon")]
    [HarmonyPatch(new[] { typeof(Sprite) })]
    static class RecipeBookRecipeMark_UpdateIcon_Patch
    {
        static void Prefix(RecipeBookRecipeMark __instance, ref Sprite iconSprite)
        {
            if (iconSprite.name == "PotionBase Wine RecipeIcon")
            {
                iconSprite = PotionEffect.GetByName("Acid", true, false, PotionEffect.allPotionEffects).icon.GetSprite();
            }
        }
    }

    [HarmonyPatch(typeof(PotionManager))]
    [HarmonyPatch(nameof(PotionManager.GetLocalizedReagentsList))]
    [HarmonyPatch(
    new Type[]{
        typeof(IAlchemySubstanceComponents),
        typeof(IAlchemySubstanceComponents),
        typeof(int),
        typeof(IngredientsListType),
        typeof(bool),
        typeof(string)
        }
    )]
    static class Patch_GetLocalizedReagentsList
    {
        static void Postfix(ref ValueTuple<string, bool> __result)
        {
            // 1) Destructure into locals
            var (text, flag) = __result;

            const string wineTag = "IngredientsAtlas\" name=\"PotionBase Wine SmallIcon";
            const string acidTag = "IconsAtlas\" name=\"Acid";

            // 2) If it contains the wine sprite tag, swap it for the acid one
            if (text.Contains(wineTag))
            {
                text = text.Replace(wineTag, acidTag);
                // 3) Reassign the tuple
                __result = (text, flag);
            }
        }
    }


    public static class SpriteHelper
    {
        public static Sprite CombineSprites(Sprite spriteA, Sprite spriteB, int offsetX = 0, int offsetY = 0)
        {
            var texA = spriteA.texture;
            var rectA = spriteA.textureRect;
            var pixelsA = texA.GetPixels((int)rectA.x, (int)rectA.y, (int)rectA.width, (int)rectA.height);

            var texB = spriteB.texture;
            var rectB = spriteB.textureRect;
            var pixelsB = texB.GetPixels((int)rectB.x, (int)rectB.y, (int)rectB.width, (int)rectB.height);

            int newW = Mathf.Max((int)rectA.width, offsetX + (int)rectB.width);
            int newH = Mathf.Max((int)rectA.height, offsetY + (int)rectB.height);

            // ← use RGBA32 so SetPixels is allowed
            var newTex = new Texture2D(newW, newH, TextureFormat.RGBA32, false);

            var clear = new Color(0, 0, 0, 0);
            var fill = new Color[newW * newH];
            for (int i = 0; i < fill.Length; i++) fill[i] = clear;
            newTex.SetPixels(fill);

            newTex.SetPixels(0, 0, (int)rectA.width, (int)rectA.height, pixelsA);
            newTex.SetPixels(offsetX, offsetY, (int)rectB.width, (int)rectB.height, pixelsB);
            newTex.Apply();

            return Sprite.Create(
              newTex,
              new Rect(0, 0, newW, newH),
              new Vector2(0.5f, 0.5f),
              spriteA.pixelsPerUnit
            );
        }

        public static Sprite CombineSpritesAlpha(
        Sprite spriteA,
        Sprite spriteB,
        int offsetX = 0,
        int offsetY = 0
        )
        {
            // 1) grab rects & raw pixel arrays
            var rectA = spriteA.textureRect;
            var pixA = spriteA.texture.GetPixels(
              (int)rectA.x, (int)rectA.y, (int)rectA.width, (int)rectA.height);

            var rectB = spriteB.textureRect;
            var pixB = spriteB.texture.GetPixels(
              (int)rectB.x, (int)rectB.y, (int)rectB.width, (int)rectB.height);

            int wA = (int)rectA.width, hA = (int)rectA.height;
            int wB = (int)rectB.width, hB = (int)rectB.height;

            // 2) determine size of the combined texture
            int newW = Mathf.Max(wA, offsetX + wB);
            int newH = Mathf.Max(hA, offsetY + hB);

            // 3) make a fresh RGBA32 texture and blank it
            var newTex = new Texture2D(newW, newH, TextureFormat.RGBA32, false);
            var blank = new Color[newW * newH];
            for (int i = 0; i < blank.Length; i++) blank[i] = Color.clear;
            newTex.SetPixels(blank);

            // 4) copy in sprite A opaque
            for (int y = 0; y < hA; y++)
                for (int x = 0; x < wA; x++)
                {
                    newTex.SetPixel(x, y, pixA[y * wA + x]);
                }

            // 5) blend sprite B on top
            for (int y = 0; y < hB; y++)
                for (int x = 0; x < wB; x++)
                {
                    int dstX = x + offsetX;
                    int dstY = y + offsetY;
                    if (dstX < 0 || dstX >= newW || dstY < 0 || dstY >= newH) continue;

                    Color src = pixB[y * wB + x];
                    if (src.a <= 0f) continue;            // nothing to draw

                    Color dst = newTex.GetPixel(dstX, dstY);

                    // standard alpha‐over blending:
                    float invA = 1f - src.a;
                    Color outC;
                    outC.r = src.r * src.a + dst.r * invA;
                    outC.g = src.g * src.a + dst.g * invA;
                    outC.b = src.b * src.a + dst.b * invA;
                    outC.a = src.a + dst.a * invA;

                    newTex.SetPixel(dstX, dstY, outC);
                }

            // 6) apply & wrap into a sprite
            newTex.Apply();
            return Sprite.Create(
              newTex,
              new Rect(0, 0, newW, newH),
              new Vector2(0.5f, 0.5f),
              spriteA.pixelsPerUnit
            );
        }

        public static Texture2D MakeReadableCopy(Sprite srcSprite)
        {
            var srcTex = srcSprite.texture;
            var srcRect = srcSprite.textureRect;  // pixel coords in atlas

            // A) Allocate a RT the size of the *sprite*:
            var rt = RenderTexture.GetTemporary(
              (int)srcRect.width, (int)srcRect.height, 0,
              RenderTextureFormat.Default,
              RenderTextureReadWrite.Linear);

            var oldRt = RenderTexture.active;
            RenderTexture.active = rt;

            // B) Blit just that sprite‐rect out of the atlas:
            var scale = new Vector2(srcRect.width / (float)srcTex.width,
                                     srcRect.height / (float)srcTex.height);
            var offset = new Vector2(srcRect.x / (float)srcTex.width,
                                     srcRect.y / (float)srcTex.height);
            Graphics.Blit(srcTex, rt, scale, offset);

            // C) Read back into a new RGBA32 texture:
            var readable = new Texture2D(
              (int)srcRect.width, (int)srcRect.height,
              TextureFormat.RGBA32,
              false);

            readable.ReadPixels(
              new Rect(0, 0, rt.width, rt.height),
              0, 0);
            readable.Apply();

            // D) Cleanup
            RenderTexture.active = oldRt;
            RenderTexture.ReleaseTemporary(rt);

            return readable;
        }

        public static Sprite ScaleSprite(Sprite srcSprite, float scaleFactor)
        {
            // 1) First make sure we have a CPU‐readable Texture2D of the exact sprite rect
            Texture2D readable = MakeReadableCopy(srcSprite);
            int srcW = readable.width;
            int srcH = readable.height;
            int newW = Mathf.RoundToInt(srcW * scaleFactor);
            int newH = Mathf.RoundToInt(srcH * scaleFactor);

            // 2) Create a new RGBA32 texture at the target size
            var scaledTex = new Texture2D(newW, newH, TextureFormat.RGBA32, false);

            // 3) Fill via bilinear sampling from the source
            for (int y = 0; y < newH; y++)
            {
                float v = (y + 0.5f) / newH;       // normalized V
                for (int x = 0; x < newW; x++)
                {
                    float u = (x + 0.5f) / newW;   // normalized U
                    Color c = readable.GetPixelBilinear(u, v);
                    scaledTex.SetPixel(x, y, c);
                }
            }

            scaledTex.Apply();

            // 4) Wrap it back up into a sprite, using the same pixelsPerUnit
            return Sprite.Create(
                scaledTex,
                new Rect(0, 0, newW, newH),
                new Vector2(0.5f, 0.5f),
                srcSprite.pixelsPerUnit
            );
        }

        public static Sprite RemoveBackground(
        Sprite srcSprite,
        Color? backgroundColor = null,
        float tolerance = 0.1f,       
        byte? newR = null, byte? newG = null, byte? newB = null, byte? newA = null)

        // 10% per-channel tolerance
        {
            // Make it readable
            Texture2D tex = MakeReadableCopy(srcSprite);
            int w = tex.width, h = tex.height;

            // Grab raw pixels
            Color32[] pixels = tex.GetPixels32();

            // Determine bg color (or let caller override)
            Color32 bg = backgroundColor.HasValue
                ? (Color32)backgroundColor.Value
                : pixels[0];  // top-left texel in the sprite region

            // Calculate byte‐level tolerance (0-255)
            byte tol = (byte)(tolerance * 255);

            // Loop once, zero alpha on “close” colors
            for (int i = 0; i < pixels.Length; i++)
            {
                var c = pixels[i];
                if (Math.Abs(c.r - bg.r) <= tol
                    && Math.Abs(c.g - bg.g) <= tol
                    && Math.Abs(c.b - bg.b) <= tol)
                {
                    if (newR.HasValue) c.r = newR.Value;
                    if (newG.HasValue) c.g = newG.Value;
                    if (newB.HasValue) c.b = newB.Value;
                    if (newA.HasValue) c.a = newA.Value;
                    
                    pixels[i] = c;
                }
            }

            // Write back & bake into a new sprite
            tex.SetPixels32(pixels);
            tex.Apply();

            return Sprite.Create(
              tex,
              new Rect(0, 0, w, h),
              new Vector2(0.5f, 0.5f),
              srcSprite.pixelsPerUnit
            );
        }
    }
}
