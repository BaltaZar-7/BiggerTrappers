#nullable disable
using Il2Cpp;
using MelonLoader;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BiggerTrappers.BT_FadeInPatch;

namespace BiggerTrappers
{
    public static class SceneHandler
    {
        private static HashSet<string> _loadedScenes = new HashSet<string>();

        private static string _currentRootRegion = "";

        private static bool _interiorEnvironmentStarted;
        private static bool _gearPhaseStarted;
        private static bool _exteriorStarted;
        private static bool _firstSceneAfterMenu = true;
        private static bool _firstSceneWasSafeHouseA = false;
        private static bool _newGameDecisionLocked = false;

        public static void HandleScene(string sceneName)
        {
            if (sceneName.ToLowerInvariant().Contains("boot") || sceneName.ToLowerInvariant().Contains("menu"))
            {
                DebugHelper.Log("[BiggerTrappers] Session reset detected");

                _currentRootRegion = "";
                _loadedScenes.Clear();
                _interiorEnvironmentStarted = false;
                _gearPhaseStarted = false;
                _exteriorStarted = false;
                _firstSceneAfterMenu = true;
                _newGameDecisionLocked = false;
                _firstSceneWasSafeHouseA = false;
                return;
            }

            if (_firstSceneAfterMenu && !_newGameDecisionLocked)
            {
                _firstSceneAfterMenu = false;
                _newGameDecisionLocked = true;

                DebugHelper.Log($"[BiggerTrappers] First scene after menu: {sceneName}");

                if (sceneName.Contains("SafeHouseA"))
                {
                    DebugHelper.Log("[BiggerTrappers] SafeHouseA was first scene after menu → enabling NEW GAME pipeline");
                    _firstSceneWasSafeHouseA = true;
                }
            }

            if (ShouldSkipScene(sceneName))
                return;

            DebugHelper.Log($"[BiggerTrappers] Scene detected: {sceneName}");

            DetectNewRegion(sceneName);

            _loadedScenes.Add(sceneName);

            TryStartExterior();
            TryStartInteriorEnvironment();
            TryStartGearPhase();
        }       
        // ======================================================
        // REGION RESET (FIXES NEW GAME BUG)
        // ======================================================

        private static void DetectNewRegion(string sceneName)
        {
            string region = "";

            if (sceneName.Contains("LakeRegion"))
                region = "LakeRegion";

            if (sceneName.Contains("SafeHouseA"))
                region = "SafeHouseA";

            if (string.IsNullOrEmpty(region))
                return;

            if (_currentRootRegion != region)
            {
                DebugHelper.Log("[BiggerTrappers] New region detected → resetting state");

                _currentRootRegion = region;

                _loadedScenes.Clear();
                _interiorEnvironmentStarted = false;
                _gearPhaseStarted = false;
                _exteriorStarted = false;
            }
        }

        // ======================================================
        // EXTERIOR (always runs)
        // ======================================================       
        private static void TryStartExterior()
        {
            if (_exteriorStarted)
                return;

            if (!_loadedScenes.Contains(Constants.Scene_LakeRegion))
                return;

            _exteriorStarted = true;

            DebugHelper.Log("[BiggerTrappers] Exterior phase starting");

            MelonCoroutines.Start(ProcessExterior());
        }

        private static IEnumerator ProcessExterior()
        {
            yield return WaitForPlayer();

            yield return null;
            yield return null;

            DebugHelper.Log("[BiggerTrappers] Running exterior modification");

            SafeHouseAModifier.ModifyExterior();
        }

        // ======================================================
        // INTERIOR ENVIRONMENT (always runs)
        // ======================================================

        private static void TryStartInteriorEnvironment()
        {
            if (_interiorEnvironmentStarted)
                return;

            bool baseLoaded =
                _loadedScenes.Contains(Constants.Scene_SafeHouseA);

            bool sandboxLoaded =
                _loadedScenes.Contains(Constants.Scene_SafeHouseA_SANDBOX);

            if (!baseLoaded || !sandboxLoaded)
                return;

            _interiorEnvironmentStarted = true;

            MelonCoroutines.Start(ProcessInteriorEnvironment());
        }

        private static IEnumerator ProcessInteriorEnvironment()
        {
            yield return WaitForPlayer();
            yield return null;

            DebugHelper.Log("[BiggerTrappers] Running interior environment");

            SafeHouseAModifier.Process_Base();
            SafeHouseAModifier.Process_Sandbox();
            SafeHouseAModifier.Process_DLC();
        }

        // ======================================================
        // GEAR PHASE (runs only ONCE per save)
        // ======================================================
        private static void TryStartGearPhase()
        {
            if (_gearPhaseStarted)
                return;

            bool baseLoaded =
                _loadedScenes.Contains(Constants.Scene_SafeHouseA);

            bool sandboxLoaded =
                _loadedScenes.Contains(Constants.Scene_SafeHouseA_SANDBOX);

            if (!baseLoaded || !sandboxLoaded)
                return;

            _gearPhaseStarted = true;

            // When you spawn right into Trappers, then the gear items spawn way later, there is need for a different command
            if (!BT_SaveDataManager.SafeHouseAConverted && _firstSceneWasSafeHouseA)
            {
                DebugHelper.Log("[BiggerTrappers] Starting NEW GAME gear phase");
                MelonCoroutines.Start(ProcessGearPhaseNewGame());
            }
            else
            {
                DebugHelper.Log("[BiggerTrappers] Starting NORMAL gear phase");
                MelonCoroutines.Start(ProcessGearPhase());
            }
        }

        private static IEnumerator ProcessGearPhase()
        {
            yield return WaitForPlayer();

            if (!ObjectUtilities.SafeHouseAAlreadyConverted())
            {
                yield return WaitForSceneObjects();
                yield return WaitForGearSpawn();
                yield return new WaitForSeconds(1f);
            }

            DebugHelper.Log("[BiggerTrappers] Running delayed gear modifications");

            SafeHouseAModifier.ModifyPlacedObjects();
            SafeHouseAModifier.ModifyPlacedObjectsSandbox();
            SafeHouseAModifier.ModifyLootSandbox();
            SafeHouseAModifier.ModifyPlacedObjectsDLC();
            BT_SaveDataManager.SafeHouseAConverted = true;
            DebugHelper.Log("[BiggerTrappers] SafeHouseA marked as converted");
            MelonCoroutines.Start(DelayedSurvivalSave());
        }

        // When you spawn right into Trappers, see above
        private static IEnumerator ProcessGearPhaseNewGame()
        {
            yield return WaitForPlayer();

            yield return WaitForSceneObjects();

            DebugHelper.Log("[BiggerTrappers] Waiting for gear spawn stabilization (New Game)");

            yield return WaitForGearSpawnExtended();

            DebugHelper.Log("[BiggerTrappers] Running delayed gear modifications (New Game)");

            SafeHouseAModifier.ModifyPlacedObjects();
            SafeHouseAModifier.ModifyPlacedObjectsSandbox();
            SafeHouseAModifier.ModifyLootSandbox();
            SafeHouseAModifier.ModifyPlacedObjectsDLC();

            BT_SaveDataManager.SafeHouseAConverted = true;

            DebugHelper.Log("[BiggerTrappers] SafeHouseA marked as converted");
            MelonCoroutines.Start(DelayedSurvivalSave());
        }

        // ======================================================
        // WAITS for the right timing to move stuff around
        // ======================================================

        private static IEnumerator WaitForPlayer()
        {
            while (GameManager.GetPlayerManagerComponent() == null)
                yield return null;
        }

        private static IEnumerator WaitForSceneObjects()
        {
            float timeout = 15f;
            float timer = 0f;

            while (GameObject.Find("INTERACTIVE_WorkBench") == null)
            {
                timer += Time.deltaTime;

                if (timer > timeout)
                {
                    MelonLogger.Warning("[BiggerTrappers] Scene object wait timeout.");
                    yield break;
                }

                yield return null;
            }

            yield return null;
            yield return null;
        }
        private static IEnumerator WaitForGearSpawnExtended()
        {
            int lastCount = -1;
            int stableFrames = 0;

            const int REQUIRED_STABLE_FRAMES = 40;
            const float MIN_STABLE_TIME = 5.5f;

            float stableTimer = 0f;

            while (true)
            {
                int currentCount = GameObject
                    .FindObjectsOfType<GearItem>(true)
                    .Length;

                if (currentCount == lastCount)
                {
                    stableFrames++;
                    stableTimer += Time.unscaledDeltaTime;
                }
                else
                {
                    stableFrames = 0;
                    stableTimer = 0f;
                }

                lastCount = currentCount;

                if (stableFrames >= REQUIRED_STABLE_FRAMES &&
                    stableTimer >= MIN_STABLE_TIME)
                {
                    break;
                }

                yield return null;
            }

            DebugHelper.Log("[BiggerTrappers] Gear spawn stabilized.");
        }

        // ======================================================
        // FILTER
        // ======================================================

        private static bool ShouldSkipScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
                return true;

            string lower = sceneName.ToLowerInvariant();

            return lower.Contains("boot")
                || lower.Contains("menu")
                || lower.Contains("empty");
        }
        private static IEnumerator WaitForGearSpawn()
        {
            const float TIMEOUT = 40f;
            float timer = 0f;

            while (timer < TIMEOUT)
            {
                GearItem[] gear = GameObject.FindObjectsOfType<GearItem>(true);

                if (gear != null && gear.Length > 0)
                {
                    DebugHelper.Log("[BiggerTrappers] Gear items detected → scene ready.");
                    yield break;
                }

                timer += Time.deltaTime;
                yield return null;
            }

            DebugHelper.Log("[BiggerTrappers] Gear wait timeout (continuing anyway).");
        }
        public static System.Collections.IEnumerator DelayedSurvivalSave()
        {
            yield return null;
            yield return null;

            GameManager.TriggerSurvivalSaveAndDisplayHUDMessage();
        }
    }
}