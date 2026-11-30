using System;
using System.Collections.ObjectModel;
using Characters;
using HarmonyLib;
using UnityEngine;

namespace Bunject.Patches.OphelineControllerPatches
{
  [HarmonyPatch(typeof(OphelineController), "LateUpdate")]
  internal class OphelineController_LateUpdatePatches
  {
    private static Exception Finalizer(Exception __exception, OphelineController __instance)
    {
      if (__exception != null)
      {
        var spriteRenderer = Traverse.Create(__instance).Field<SpriteRenderer>("spriteRenderer").Value;
        ReadOnlyDictionary<string, Sprite> sprites;
        string prefix;
        
        if (GameManager.GeneralProgression.IsOphelineDisguisedAsPaquerette)
        {
            sprites = AssetsManager.PaqueretteSprites;
            prefix = "paquerette";
        }
        else
        {
            sprites = AssetsManager.PaqueretteDisguisedAsOphelineSprites;
            prefix = "opheline";
        }
        spriteRenderer.sprite = sprites[$"{prefix}{GameManager.CurrentBunburrowStyle.SpriteSheetsID}_{int.Parse(spriteRenderer.sprite.name.Split('_')[1]) + 12}"];
      }
      return null;
    }
  }
}