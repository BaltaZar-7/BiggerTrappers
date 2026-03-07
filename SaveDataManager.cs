#nullable disable
using HarmonyLib;
using Il2Cpp;
using Il2CppNewtonsoft.Json;
using ModData;
using Newtonsoft.Json;
using System;
using JsonConvert = Newtonsoft.Json.JsonConvert;

namespace BiggerTrappers
{
    internal static class BT_SaveDataManager
    {
        private static readonly ModDataManager ModData =
            new ModDataManager(nameof(BiggerTrappers));

        private const string SUFFIX = "btdata";

        internal static bool SafeHouseAConverted = false;

        // ================= SAVE =================

        internal static void OnSaveGame()
        {
            BT_ModSaveData data = new BT_ModSaveData
            {
                SafeHouseAConverted = SafeHouseAConverted
            };

            string json = JsonConvert.SerializeObject(data);
            ModData.Save(json, SUFFIX);

            DebugHelper.Log("[BiggerTrappers] SaveData saved");
        }

        // ================= LOAD =================

        internal static void OnLoadGame()
        {
            string json = ModData.Load(SUFFIX);

            if (string.IsNullOrEmpty(json))
            {
                OnNewGame();
                return;
            }

            BT_ModSaveData data =
                JsonConvert.DeserializeObject<BT_ModSaveData>(json);

            SafeHouseAConverted = data?.SafeHouseAConverted ?? false;

            DebugHelper.Log($"[BiggerTrappers] SaveData loaded (Converted={SafeHouseAConverted})");
        }

        // ================= RESET =================

        internal static void OnNewGame()
        {
            SafeHouseAConverted = false;

            DebugHelper.Log("[BiggerTrappers] SaveData reset");
        }
    }

    // =====================================================
    // PATCHES
    // =====================================================

    // SAVE
    [HarmonyPatch(typeof(SaveGameSlots),
        nameof(SaveGameSlots.WriteSlotToDisk),
        new Type[] { typeof(SlotData), typeof(SaveGameSlots.Timestamp) })]
    internal class BT_SavePatch
    {
        private static void Prefix()
        {
            BT_SaveDataManager.OnSaveGame();
        }
    }

    // LOAD
    [HarmonyPatch(typeof(GameManager),
        nameof(GameManager.LoadSaveGameSlot),
        new Type[] { typeof(string), typeof(int) })]
    internal class BT_LoadPatch
    {
        private static void Postfix()
        {
            BT_SaveDataManager.OnLoadGame();
        }
    }

    // NEW GAME
    [HarmonyPatch(typeof(SaveGameSlots),
        nameof(SaveGameSlots.CreateSlot),
        new Type[] { typeof(string), typeof(SaveSlotType), typeof(uint), typeof(Episode) })]
    internal class BT_NewGamePatch
    {
        private static void Postfix()
        {
            BT_SaveDataManager.OnNewGame();
        }
    }

    // MAIN MENU RESET
    [HarmonyPatch(typeof(GameManager), nameof(GameManager.DoExitToMainMenu))]
    [HarmonyPatch(typeof(GameManager), nameof(GameManager.LoadMainMenu))]
    internal class BT_MainMenuPatch
    {
        private static void Postfix()
        {
            BT_SaveDataManager.OnNewGame();
        }
    }
}