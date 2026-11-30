using System;
using System.Collections.ObjectModel;
using Characters;
using HarmonyLib;
using UnityEngine;

namespace Bunject.Patches.HerbeControllerPatches
{
  [HarmonyPatch(typeof(HerbeController), "LateUpdate")]
  internal class HerbeController_LateUpdatePatches
  {
    private static Exception Finalizer(Exception __exception, HerbeController __instance)
    {
      if (__exception != null)
      {
        var spriteRenderer = Traverse.Create(__instance).Field<SpriteRenderer>("spriteRenderer").Value;
        var sprites = AssetsManager.PaqueretteDisguisedAsHerbeSprites;

        spriteRenderer.sprite = sprites[$"herbe{GameManager.CurrentBunburrowStyle.SpriteSheetsID}_{int.Parse(spriteRenderer.sprite.name.Split('_')[1]) + 12}"];
      }
      return null;
    }
  }
}