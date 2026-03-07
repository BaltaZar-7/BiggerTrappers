#nullable disable
using HarmonyLib;
using Il2Cpp;
using UnityEngine;
using System.Reflection;
// Extends black screen for the first scene load to hide repositioning of gear items and furniture

namespace BiggerTrappers
{
    [HarmonyPatch(typeof(CameraFade), nameof(CameraFade.FadeIn))]
    internal static class BT_FadeInPatch
    {
        private const float EXTRA_DELAY = 1.2f;
        static void Prefix(ref float time, ref float delay)
        {
            UnityEngine.SceneManagement.Scene scene =
                UnityEngine.SceneManagement.SceneManager.GetActiveScene();

            if (!scene.name.Equals(Constants.Scene_SafeHouseA))
                return;

            if (BT_SaveDataManager.SafeHouseAConverted)
                return;

            delay += EXTRA_DELAY;

            DebugHelper.Log($"[BiggerTrappers] FadeIn delayed by {EXTRA_DELAY}s");
        }   
    }
}