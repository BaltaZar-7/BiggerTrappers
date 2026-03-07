#nullable disable
using BiggerTrappers;
using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using UnityEngine;
using static BiggerTrappers.BT_FadeInPatch;

namespace BiggerTrappers
{
    public static class ObjectUtilities
    {
        private static Dictionary<string, GameObject> _cache = new();

        // ============================================================
        // FIND WITH CACHE (hierarchy path)
        // ============================================================

        public static GameObject FindCached(string path)
        {
            if (_cache.TryGetValue(path, out GameObject cached))
            {
                if (cached != null)
                    return cached;
            }

            GameObject found = GameObject.Find(path);

            if (found != null)
                _cache[path] = found;

            return found;
        }

        // ============================================================
        // Already converted check
        // ============================================================
        public static bool SafeHouseAAlreadyConverted()
        {
            if (BT_SaveDataManager.SafeHouseAConverted)
                return true;

            UnityEngine.SceneManagement.Scene scene =
                UnityEngine.SceneManagement.SceneManager.GetActiveScene();

            if (!scene.name.Contains("SafeHouseA"))
                return false;

            GameObject[] allObjects = ObjectUtilities.GetAllObjects();

            foreach (GameObject go in allObjects)
            {
                if (go.name.Contains("(PLACED)"))
                {
                    DebugHelper.Log("[BiggerTrappers] PLACED object detected → skipping initial furniture reposition.");

                    // Save to moddata, no more scan
                    BT_SaveDataManager.SafeHouseAConverted = true;

                    return true;
                }
            }

            return false;
        }

        // ============================================================
        // GET ALL OBJECTS
        // ============================================================

        public static GameObject[] GetAllObjects()
        {
            return GameObject.FindObjectsOfType<GameObject>(true);
        }

        // ============================================================
        // MOVE BY NAME
        // ============================================================

        public static void MoveByExactName(string objectName, Vector3 newPos)
        {
            GameObject[] allObjects = GetAllObjects();

            foreach (GameObject go in allObjects)
            {
                if (go.name != objectName)
                    continue;

                if (!go.activeInHierarchy)
                    continue;

                GearItem gear = go.GetComponent<GearItem>();

                if (gear != null)
                {
                    if (!gear.enabled)
                        continue;
                }

                go.transform.position = newPos;

                DebugHelper.Log($"[BiggerTrappers] Moved {objectName}");
                return;
            }

            DebugHelper.Log($"[BiggerTrappers] {objectName} not found!");
        }
        // Stack items for gearitems if multiple spawn
        public static void MoveAllByExactNameWithYOffset(
            string objectName,
            Vector3 basePosition,
            float yOffsetPerInstance = 0.04f)
        {
            GameObject[] allObjects = GetAllObjects();
            int moved = 0;

            foreach (GameObject go in allObjects)
            {
                if (go.name != objectName)
                    continue;

                if (!go.activeInHierarchy)
                    continue;

                if (go.GetComponent<GearItem>() == null)
                    continue;

                Vector3 finalPos = basePosition;

                if (moved > 0)
                    finalPos.y += yOffsetPerInstance * moved;

                go.transform.position = finalPos;
                moved++;
            }

            if (moved > 0)
                DebugHelper.Log($"[BiggerTrappers] Moved {moved} instances of {objectName} with Y offset.");
            else
                DebugHelper.Log($"[BiggerTrappers] No valid instances found for {objectName}");
        }
        // Stack items for gearitems if multiple spawn (bigger offset)
        public static void MoveAllByExactNameWithYOffsetStack(
            string objectName,
            Vector3 basePosition,
            float yOffsetPerInstance = 0.15f)
        {
            GameObject[] allObjects = GetAllObjects();
            int moved = 0;

            foreach (GameObject go in allObjects)
            {
                if (go.name != objectName)
                    continue;

                if (!go.activeInHierarchy)
                    continue;

                if (go.GetComponent<GearItem>() == null)
                    continue;

                Vector3 finalPos = basePosition;

                if (moved > 0)
                    finalPos.y += yOffsetPerInstance * moved;

                go.transform.position = finalPos;
                moved++;
            }

            if (moved > 0)
                DebugHelper.Log($"[BiggerTrappers] Moved {moved} instances of {objectName} with Y offset.");
            else
                DebugHelper.Log($"[BiggerTrappers] No valid instances found for {objectName}");
        }
        // ============================================================
        // CHILD SPAWNER REPOSITION (position + rotation + optional scale)
        // ============================================================

        public static void RepositionChildSpawners(
            string parentPath,
            string childName,
            Dictionary<int, (Vector3 position, Vector3 rotation, Vector3? scale)> indexTransforms,
            string objectType = "objects"
        )
        {
            if (string.IsNullOrEmpty(parentPath) ||
                string.IsNullOrEmpty(childName) ||
                indexTransforms == null ||
                indexTransforms.Count == 0)
                return;

            GameObject parent = FindCached(parentPath);
            if (parent == null)
            {
                DebugHelper.Log($"[ObjectUtils] Parent not found: {parentPath}");
                return;
            }

            Transform parentTransform = parent.transform;
            int childCount = parentTransform.childCount;
            int modified = 0;

            foreach (KeyValuePair<int, (Vector3 position, Vector3 rotation, Vector3? scale)> entry in indexTransforms)
            {
                int index = entry.Key;

                if (index < 0 || index >= childCount)
                {
                    DebugHelper.Log($"[ObjectUtils] Invalid index {index} for {objectType}");
                    continue;
                }

                Transform child = parentTransform.GetChild(index);

                if (child == null)
                    continue;

                if (!child.name.Contains(childName))
                    continue;

                // Position + Rotation
                child.SetPositionAndRotation(
                    entry.Value.position,
                    Quaternion.Euler(entry.Value.rotation)
                );

                // Optional Scale
                if (entry.Value.scale.HasValue)
                {
                    child.localScale = entry.Value.scale.Value;
                }

                modified++;
            }

            DebugHelper.Log($"[ObjectUtils] Repositioned {modified} {objectType}");
        }
        // ============================================================
        // Disable all children by name 
        // ============================================================

        public static void DisableChildrenByName(string parentPath, string childName)
        {
            GameObject parent = FindCached(parentPath);
            if (parent == null)
                return;

            Transform parentTransform = parent.transform;
            int disabled = 0;

            for (int i = 0; i < parentTransform.childCount; i++)
            {
                Transform child = parentTransform.GetChild(i);

                if (child != null && child.name.Contains(childName))
                {
                    child.gameObject.SetActive(false);
                    disabled++;
                }
            }

            DebugHelper.Log($"[BiggerTrappers] Disabled {disabled} {childName}");
        }        
    }
}