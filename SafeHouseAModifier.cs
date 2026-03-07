#nullable disable
using BiggerTrappers;
using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using UnityEngine;

namespace BiggerTrappers
{
    public static class SafeHouseAModifier
    {
        // ============================================================
        // ENTRY POINTS (scene specifikus)
        // ============================================================

        public static void Process_Base()
        {
            DebugHelper.Log("[BiggerTrappers] Processing SafeHouseA");

            ModifyShadowCasters();
            ModifyLights();
            ModifyDoorInside();
        }

        public static void Process_Sandbox()
        {
            DebugHelper.Log("[BiggerTrappers] Processing SafeHouseA_SANDBOX");

            ModifyCabin();
            ModifyWindow();
        }

        public static void Process_DLC()
        {
            DebugHelper.Log("[BiggerTrappers] Processing SafeHouseA_DLC01");
        }

        // ============================================================
        // EXTERIOR
        // ============================================================
        public static void ModifyExterior()
        {
            // Building
            DebugHelper.Log("[BiggerTrappers] Processing Trappers' Exterior building");

            GameObject exterior = GameObject.Find("STR_CabinAExteriorBase_Prefab");

            if (exterior == null)
            {
                DebugHelper.Log("[BiggerTrappers] Exterior prefab not found.");
                return;
            }
            exterior.transform.position = new Vector3(41.6214f, 15.0949f, 22.1625f);
            exterior.transform.localScale = new Vector3(1.5f, 1f, 1f);

            //Door
            GameObject door2 = GameObject.Find("OBJ_DoorCabinEExterior_Prefab");

            if (door2 == null)
            {
                DebugHelper.Log("[BiggerTrappers] Exterior Door prefab not found.");
                return;
            }
            door2.transform.position = new Vector3(37.704f, 16.0614f, 27.0385f);
            door2.transform.localScale = new Vector3(1f, 1f, 0.5f);

            // Chimney Smoke
            GameObject smoke = GameObject.Find("FX_SmokeChimneyA_prefab");

            if (smoke == null)
            {
                DebugHelper.Log("[BiggerTrappers] Chimney smoke prefab not found.");
                return;
            }
            smoke.transform.position = new Vector3(46.6782f, 22.8435f, 20.0988f);

            DebugHelper.Log("[BiggerTrappers] Exterior modified.");
        }

        // ============================================================
        // CABIN
        // ============================================================

        private static void ModifyCabin()
        {
            GameObject cabin = GameObject.Find("STC_CabinA2_Prefab");
            if (cabin == null)
            {
                DebugHelper.Log("[BiggerTrappers] Cabin not found.");
                return;
            }

            cabin.transform.localScale = new Vector3(1.5f, 1f, 1f);
            cabin.transform.position = new Vector3(-2.173f, 0f, 3.674f);

            GameObject trapdoor = GameObject.Find("STR_SafeHouseATrapDoor");
            if (trapdoor != null)
            {
                trapdoor.transform.localScale = new Vector3(1.1f, 0.7f, 0.7f);
                trapdoor.transform.position = new Vector3(-1.925f, -0.0243f, 5.8003f);
            }

            DebugHelper.Log("[BiggerTrappers] Cabin modified.");           
        }

        // ============================================================
        // Disabling Shadow_Casters (I couldnt see them, so I couldnt reposition neither)
        // ============================================================

        private static void ModifyShadowCasters()
        {
            string path = "Root/Art/LightBlockerGroup";

            ObjectUtilities.DisableChildrenByName(
                path,
                "Shadow_Caster"
            );

            // --------------------------------------------------------
            // Windows reposition (by index)
            // --------------------------------------------------------

            var windowTransforms = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 5, (new Vector3(-5.7216f, 1.3393f, 5.8688f), new Vector3(0, 90.0001f, 0), new Vector3(1f, 1f, 1f)) },
                { 1, (new Vector3(-5.676f, 1.3664f, 1.7661f), new Vector3(0, 90.0002f, 0), new Vector3(1f, 1f, 1f)) },
                { 2, (new Vector3(-0.54f, 1.3829f, 0.416f), new Vector3(-0, 0.0002f, 0), new Vector3(1.5f, 1f, 1f)) },
                { 4, (new Vector3(-2f, 1.3848f, 8.9224f), new Vector3(-0, 180f, 0), new Vector3(1.5f, 1f, 1f)) },
                { 3, (new Vector3(-1.98f, 3.9483f, 8.9224f), new Vector3(-0, 180f, 0), new Vector3(1.5f, 1f, 1f)) },
                { 6, (new Vector3(1.685f, 1.364f, 7.1846f), new Vector3(-0, 270f, 0), new Vector3(1f, 1f, 1f)) },
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Geo/",
                "Obj_WindowCabinA2_Prefab",
                windowTransforms,
                "windows"
            );

            var fxTransforms = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 0, (new Vector3(1.3041f, 1.141f, 7.25f), Vector3.zero, null) },
                { 5, (new Vector3(-2.052f, 1.315f, 8.55f), Vector3.zero, null) },
                { 3, (new Vector3(-3.895f, 1.041f, -1.255f), Vector3.zero, null) },
                { 4, (new Vector3(-0.75f, 1.315f, 0.616f), Vector3.zero, null) },
                { 6, (new Vector3(-2f, 3.753f, 8.55f), Vector3.zero, null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/FX/",
                "FX_DustFloatA_Prefab",
                fxTransforms,
                "fx dust"
            );

            DebugHelper.Log("[BiggerTrappers] ShadowCasters disabled, Windows + FX repositioned.");
        }

        private static void ModifyLights()
        {
            //SHAFTS
            var Lightshaft1 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 0, (new Vector3(-5.774f, 1.42f, 1.803f), new Vector3(-0, 171.0518f, -0), null) },//ShaftB
                { 1, (new Vector3(-5.774f, 1.42f, 5.886f), new Vector3(-0, 179.9998f, -0), null) }//ShaftB                
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Lighting/LightShafts/",
                "FX_LightshaftGimbleMorningShaftB_Prefab",
                Lightshaft1,
                "lightshaft1"
            );
            
            var Lightshaft2 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 2, (new Vector3(1.76f, 1.442f, 7.183f), new Vector3(-0, -0.0002f, 0), null) }//ShaftE
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Lighting/LightShafts/",
                "FX_LightshaftGimbleAfternoonShaftE_Prefab",
                Lightshaft2,
                "lightshaft2"
            );

            var Lightshaft3 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 3, (new Vector3(-4.07f, 1.47f, -1.38f), new Vector3(-0, 179.9998f, -0), new Vector3(1.7f, 1f, 1f)) },//ShaftA
                { 4, (new Vector3(-0.559f, 1.458f, 0.6f), new Vector3(-0, 179.9998f, -0), new Vector3(1.7f, 1f, 1f)) },//ShaftA
                { 5, (new Vector3(-1.93f, 4.024f, 8.905f), new Vector3(0, 0, 0), new Vector3(1.9f, 1f, 1f)) },//ShaftA_upper
                { 6, (new Vector3(-1.98f, 1.443f, 8.84f), new Vector3(0, 0, 0), new Vector3(1.7f, 1f, 1f)) }//ShaftA
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Lighting/LightShafts/",
                "FX_LightshaftGimbleNoTODShaftA_Prefab",
                Lightshaft3,
                "lightshaft3"
            );

            //LIGHTS
            var windowpointlights = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 0, (new Vector3(-2.099f, 4.314f, 8.593f), new Vector3(36.7342f, 100.7125f, 131.1842f), null) },
                { 1, (new Vector3(0.913f, 1.2568f, 7.16f), new Vector3(0, 0, 0), null) },
                { 2, (new Vector3(-1.9699f, 3.62f, 7.91f), new Vector3(0, 0, 0), null) },
                { 3, (new Vector3(-1.26f, 3.19f, 8.294f), new Vector3(0, 0, 0), null) },
                { 4, (new Vector3(-1.966f, 0.808f, 8.494f), new Vector3(0, 0, 0), null) },
                { 5, (new Vector3(-0.53f, 1.73f, 1.38f), new Vector3(0, 0, 0), null) },
                { 6, (new Vector3(-0.64f, 1.042f, 0.667f), new Vector3(0, 0, 0), null) },
                { 9, (new Vector3(0.888f, 1.875f, 7.108f), new Vector3(0, 0, 0), null) },
                { 10, (new Vector3(-4.93f, 1.427f, 6.01f), new Vector3(0, 0, 0), null) },
                { 11, (new Vector3(-4.991f, 2.077f, 5.934f), new Vector3(0, 0, 0), null) },
                { 12, (new Vector3(-5.03f, 2.06f, 1.8f), new Vector3(0, 0, 0), null) },
                { 13, (new Vector3(-5.03f, 0.943f, 1.898f), new Vector3(0, 0, 0), null) },
                { 14, (new Vector3(-2.066f, 1.845f, 8.494f), new Vector3(0, 0, 0), null) },
                { 15, (new Vector3(-4.66f, 0.585f, 7.317f), new Vector3(0, 0, 0), null) },
                { 16, (new Vector3(-1.64f, 2.332f, 1.052f), new Vector3(0, 0, 0), null) },
                { 17, (new Vector3(-4.913f, 0.604f, 6.74f), new Vector3(0, 0, 0), null) },
                { 18, (new Vector3(-1.112f, 1.192f, 7.108f), new Vector3(0, 0, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Lighting/SafeHouseALight_Prefab/Lights_DayOnly/WindowLight/",
                "Point light",
                windowpointlights,
                "windowlights"
            );

            //because of typo
            var windowpointlights2 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 7, (new Vector3(0.913f, 1.2568f, 7.16f), new Vector3(0, 0, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Lighting/SafeHouseALight_Prefab/Lights_DayOnly/WindowLight/",
                ")oint light",
                windowpointlights2,
                "windowlights2"
            );

            var pointlightShadow = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 8, (new Vector3(-4.041f, 1.864f, -0.62f), new Vector3(0, 0, 0), null) }//PointLightShadow
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Lighting/SafeHouseALight_Prefab/Lights_DayOnly/WindowLight/",
                "Point light Shadow",
                pointlightShadow,
                "shadowlights"
            );

            var pointlights = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 8, (new Vector3(0.7428f, 1.0348f, 8.0639f), new Vector3(0, 0, 0), null) },
                { 15, (new Vector3(15.05f, 0.24f, 3.52f), new Vector3(0, 0, 0), null) },
                { 14, (new Vector3(-0.472f, 0.806f, 2.26f), new Vector3(0, 0, 0), null) },
                { 16, (new Vector3(-2.85f, 0.44f, 15f), new Vector3(0, 0, 0), null) },
                { 26, (new Vector3(-15f, 1.521f, 4.78f), new Vector3(0, 0, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Lighting/SafeHouseALight_Prefab/Lights_DayOnly/",
                "Point light",
                pointlights,
                "lights"
            );
            //Capital "L"
            var pointlights2 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 23, (new Vector3(-1.138f, 1.525f, 1.27f), new Vector3(0, 0, 0), null) },
                { 29, (new Vector3(-4.132f, 1.7171f, 7.75f), new Vector3(0, 0, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Lighting/SafeHouseALight_Prefab/Lights_DayOnly/",
                "Point Light",
                pointlights2,
                "lights2"
            );
        }

        private static void ModifyWindow()
        {
            GameObject window = GameObject.Find("Obj_WindowCabinB_Prefab");
            if (window == null)
            {
                DebugHelper.Log("[BiggerTrappers] window not found.");
                return;
            }
            window.transform.localScale = new Vector3(1.6f, 1f, 1f);
            window.transform.position = new Vector3(-4.05f, 1.384f, -1.4226f);
        }

        private static void ModifyDoorInside()
        {
            GameObject door1 = GameObject.Find("Interactive_DoorCabinC_Prefab");
            if (door1 == null)
            {
                DebugHelper.Log("[BiggerTrappers] Inside door not found.");
                return;
            }
            door1.transform.position = new Vector3(-6f, -0.0277f, -0.5947f);
            door1.transform.localScale = new Vector3(1f, 1f, 0.5f);
        }

        // ============================================================
        // The Entities above are modified in every scene load. The ones below are only modified once per save file!
        // ============================================================

        public static void ModifyPlacedObjects()
        {
            // If there is PLACED objects, this prevents it to even try to move
            if (ObjectUtilities.SafeHouseAAlreadyConverted())
                return;                  

            var windowTransformsStart = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 7, (new Vector3(-0.54f, 1.3829f, 0.416f), new Vector3(-0, 0.0002f, 0), new Vector3(1.5f, 1f, 1f)) },  //these two needs for the first scene load as the child hierarchy is different
                { 8, (new Vector3(-5.676f, 1.3664f, 1.7661f), new Vector3(0, 90.0002f, 0), new Vector3(1f, 1f, 1f)) }   //these two needs for the first scene load as the child hierarchy is different
            };

            ObjectUtilities.RepositionChildSpawners(
                "Root/Art/Geo/",
                "Obj_WindowCabinA2_Prefab",
                windowTransformsStart,
                "windowsStart"
            );

            //MOD items
            ObjectUtilities.MoveAllByExactNameWithYOffset(
                "GEAR_ARC_nails",
                new Vector3(0.773f, 0.6972f, 4.6307f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_Sundial",
                new Vector3(1.4676f, 0.6989f, 5.4088f)
            );
        }
        public static void ModifyPlacedObjectsSandbox()
        {
            // If there is PLACED objects, this prevents it to even try to move
            if (ObjectUtilities.SafeHouseAAlreadyConverted())
                return;

            var shelvesA = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 12, (new Vector3(1.4646f, 1.5864f, 5.6161f), new Vector3(0, 270f, 0), null) },
                { 2, (new Vector3(-5.527f, 1.623f, 7.113f), new Vector3(-0, 90.0002f, -0), null) },
                { 3, (new Vector3(-2.2f, 1.5202f, -0.5927f), new Vector3(0, 269.9998f, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Geo/Breakdowns (non-interactive in Story)/",
                "Obj_ShelveA_Prefab",
                shelvesA,
                "shelvesA"
            );

            var metalBoxes = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 2, (new Vector3(0.8036f, -0.0206f, 7.352f), new Vector3(-0, 355.7304f, 0), null) },
                { 3, (new Vector3(0.811f, -0.0206f, 8.031f), new Vector3(0, 183.8975f, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Containers/",
                "CONTAINER_MetalBox",
                metalBoxes,
                "metalBoxes"
            );

            var plasticBox = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 4, (new Vector3(1.4f, 1.6045f, 5.951f), new Vector3(-0, 270f, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Containers/",
                "CONTAINER_PlasticBox",
                plasticBox,
                "plasticBox"
            );

            var basin = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 21, (new Vector3(-2.2437f, 1.5322f, -1.0517f), new Vector3(0, 0, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Geo/Breakdowns (non-interactive in Story)/",
                "INTERACTIVE_BasinA",
                basin,
                "basin"
            );

            ObjectUtilities.MoveByExactName(
               "Obj_ShelveB_Prefab",
               new Vector3(1.194f, -0.033f, 3.926f)
            );
            ObjectUtilities.MoveByExactName(
               "Obj_BenchD_Prefab",
               new Vector3(0.378f, -0.022f, 6.048f)
            );
            ObjectUtilities.MoveByExactName(
                "OBJ_GunRackDouble_Prefab",
                new Vector3(1.654f, 1.348f, 2.859f)
            );
            ObjectUtilities.MoveByExactName(
                "CONTAINER_SafeB",
                new Vector3(1.28f, -0.0061f, 2.9959f)
            );
            ObjectUtilities.MoveByExactName(
                "CONTAINER_SafeB (1)",
                new Vector3(1.28f, -0.0061f, 2.9959f)
            );
            ObjectUtilities.MoveByExactName(
                "INTERACTIVE_SafehouseBed",
                new Vector3(1f, -0.002f, 7.731f)
            );
            ObjectUtilities.MoveByExactName(
                "INTERACTIVE_WorkBench",
                new Vector3(0.95f, 0.328f, 5.514f)
            );
            ObjectUtilities.MoveByExactName(
                "OBJ_TableSinkA_Prefab",
                new Vector3(-1.52f, - 0.0107f, 1.1262f)
            );
            ObjectUtilities.MoveByExactName(
                "Obj_ShelveC_Prefab",
                new Vector3(1f, -0.0256f, 1.7112f)
            );
        }
        //GEAR ITEMS
        public static void ModifyLootSandbox()
        {
            // If there is PLACED objects, this prevents it to even try to move
            if (ObjectUtilities.SafeHouseAAlreadyConverted())
                return;

            ObjectUtilities.MoveByExactName(
                "GEAR_SharpeningStone",
                new Vector3(0.66f, 0.6969f, 5.911f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_RifleCleaningKit",
                new Vector3(-1.52f, 0.798f, 0.811f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_CoffeeTin",
               new Vector3(0.981f, 0.762f, 1.314f)
           );
            ObjectUtilities.MoveByExactName(
                "GEAR_CoffeeCup",
                new Vector3(-4.8976f, 0.7923f, 8.1735f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_GreenTeaPackage",
                new Vector3(1.047f, 0.075f, 1.928f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_SewingKit",
                new Vector3(0.6735f, -0.021f, 4.5686f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_CanOpener",
                new Vector3(0.6979f, 0.403f, 1.4447f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_SimpleTools",
                new Vector3(1.506f, 1.606f, 5.027f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_CandyBar",
                new Vector3(0.602f, -0.0205f, 6.6459f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_MagnifyingLens",
                new Vector3(1.58f, -0.018f, 2.5624f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffset(
                "GEAR_CannedSardines",
                new Vector3(1.335f, 0.3988f, 1.789f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffsetStack(
                "GEAR_CondensedMilk",
                new Vector3(0.942f, 0.398f, 1.861f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffsetStack(
                "GEAR_PeanutButter",
                new Vector3(1.095f, 0.4007f, 2.013f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffsetStack(
                "GEAR_DogFood",
                new Vector3(0.942f, 0.398f, 1.861f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffsetStack(
                "GEAR_TomatoSoupCan",
                new Vector3(0.995f, 0.4007f, 2.013f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffsetStack(
                "GEAR_PinnacleCanPeaches",
                new Vector3(1.295f, 0.4007f, 2.013f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_MapleSyrup",
               new Vector3(0.895f, 0.4007f, 2.013f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_KetchupChips",
               new Vector3(1.235f, 0.3988f, 1.789f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffsetStack(
                "GEAR_CannedBeans",
                new Vector3(1.295f, 0.4007f, 2.013f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffset(
                "GEAR_Soda",
                new Vector3(1.074f, 0.4339f, 1.8216f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffset(
                "GEAR_SodaOrange",
                new Vector3(-1.987f, 0.4048f, 8.6869f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffset(
                "GEAR_Newsprint",
                new Vector3(0.693f, 0.6969f, 4.898f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_PackMatches",
                new Vector3(0f, 0.7938f, 0.7156f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_Hammer",
                new Vector3(0.5638f, 0.6969f, 4.7104f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_Knife",
                new Vector3(0.65f, 0.695f, 6.113f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffset(
                "GEAR_GranolaBar",
                new Vector3(0.7596f, -0.0306f, 6.739f)
            );          
            ObjectUtilities.MoveByExactName(
                "GEAR_Hacksaw",
                new Vector3(0.5638f, 0.6969f, 4.7104f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_DustingSulfur",
                new Vector3(-2.2716f, 1.531f, -0.6994f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_Rifle",
               new Vector3(1.55f, 1.4661f, 2.7979f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_Revolver",
               new Vector3(-1.639f, 0.819f, 1.091f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_Cloth",
                new Vector3(1.0264f, 0.7f, 5.3677f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_LeatherDried",
                new Vector3(1.0264f, 0.7f, 5.8677f)
            );
            ObjectUtilities.MoveByExactName(
                "GEAR_BookBopen",
                new Vector3(0.593f, 0.6969f, 5.398f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffset(
                "GEAR_BookC",
                new Vector3(0.693f, 0.7169f, 5.398f)
            );
            ObjectUtilities.MoveAllByExactNameWithYOffset(
                "GEAR_BookA",
                new Vector3(0.593f, 0.6969f, 5.498f)
            );
            //ammo_singles1
            var singleammorifleS1 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 0, (new Vector3(1.2477f, 0.695f, 4.6028f), new Vector3(0, 348.0161f, 0), null) },
                { 1, (new Vector3(1.1613f, 0.695f, 4.6462f), new Vector3(-0, 200.9343f, 0), null) }              
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_singles1/",
                "GEAR_RifleAmmoSingle",
                singleammorifleS1,
                "singleammorifleS1"
            );
            var ammoboxrevoS1 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 2, (new Vector3(1.307f, 1.603f, 5.3072f), new Vector3(0, 244.5816f, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_singles1/",
                "GEAR_RevolverAmmoBox",
                ammoboxrevoS1,
                "ammoboxrevoS1"
            );
            //ammosingles2
            var singleammorifleS2 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 0, (new Vector3(1.2477f, 0.695f, 4.6028f), new Vector3(0, 348.0161f, 0), null) },
                { 1, (new Vector3(1.1613f, 0.695f, 4.6462f), new Vector3(-0, 200.9343f, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_singles2/",
                "GEAR_RifleAmmoSingle",
                singleammorifleS2,
                "singleammorifleS2"
            );
            var ammoboxrevoS2 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 2, (new Vector3(1.407f, 1.603f, 5.3072f), new Vector3(-0, 172.6715f, -0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_singles2/",
                "GEAR_RevolverAmmoBox",
                ammoboxrevoS2,
                "ammoboxrevoS2"
            );
            //ammobox1
            var singleammorevoAB1 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 1, (new Vector3(-5.4089f, 0.0143f, 3.3225f), new Vector3(-0, 319.5155f, 0), null) },
                { 2, (new Vector3(-5.3784f, 0.084f, 3.2634f), new Vector3(-0, 51.848f, -0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_box1/",
                "GEAR_RevolverAmmoSingle",
                singleammorevoAB1,
                "singleammorevoAB1"
            );
            var ammoboxrifleAB1 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 0, (new Vector3(-2.2788f, 1.531f, -0.5169f), new Vector3(0, 0, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_box1/",
                "GEAR_RifleAmmoBox",
                ammoboxrifleAB1,
                "ammoboxrifleAB1"
            );
            //ammobox2
            var singleammorevoAB2 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 1, (new Vector3(0.6306f, 0.702f, 6.3709f), new Vector3(-0, 51.848f, -0), null) },
                { 2, (new Vector3(0.6522f, 0.702f, 6.4482f), new Vector3(-0, 266.7819f, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_box2/",
                "GEAR_RevolverAmmoSingle",
                singleammorevoAB2,
                "singleammorevoAB2"
            );
            var ammoboxrifleAB2 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 0, (new Vector3(1.19f, 1.4547f, 3.7556f), new Vector3(-0, 260.4989f, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_box2/",
                "GEAR_RifleAmmoBox",
                ammoboxrifleAB2,
                "ammoboxrifleAB2"
            );
            //ammobox3
            var singleammorevoAB3 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 1, (new Vector3(-1.944f, -0.0206f, 1.153f), new Vector3(-0, 51.848f, -0), null) },
                { 2, (new Vector3(-5.068f, -0.0206f, 4.804f), new Vector3(-0, 51.848f, -0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_box3/",
                "GEAR_RevolverAmmoSingle",
                singleammorevoAB3,
                "singleammorevoAB3"
            );
            var ammoboxrifleAB3 = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 0, (new Vector3(1.083f, 0.095f, 3.689f), new Vector3(-0, 313.6927f, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Gear/Ammo/ammo_box3/",
                "GEAR_RifleAmmoBox",
                ammoboxrifleAB3,
                "ammoboxrifleAB3"
            );

            var bookcooking = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 1, (new Vector3(-4.1917f, 0.561f, 8.4338f), new Vector3(0, 0, 0), null) },
                { 2, (new Vector3(1.189f, 1.204f, 3.609f), new Vector3(82.1287f, 346.3117f, 159.4633f), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Design/Research/",
                "GEAR_BookCooking",
                bookcooking,
                "bookcooking"
            );

            var cupA = new Dictionary<int, (Vector3, Vector3, Vector3?)>
            {
                { 15, (new Vector3(-1.2197f, 0.8124f, 1.2203f), new Vector3(-0, 0, 0), null) },
                { 17, (new Vector3(-5.445f, 1.6594f, 6.767f), new Vector3(0, 0, 0), null) },
                { 19, (new Vector3(-5.513f, 1.6594f, 6.6303f), new Vector3(0, 0, 0), null) }
            };

            ObjectUtilities.RepositionChildSpawners(
                "RootSandbox/Geo/Breakdowns (non-interactive in Story)/",
                "OBJ_CupA_Prefab",
                cupA,
                "cupA"
            );

            // Couldnt move the lantern, so we remove it to prevent it floating around
            GameObject lampObj = GameObject.Find("GEAR_KeroseneLampB");
            if (lampObj == null)
                return;

            GearItem gear = lampObj.GetComponent<GearItem>();
            if (gear == null)
                return;

            if (gear.m_HasBeenEquippedAndUsed ||
                gear.m_BeenInPlayerInventory ||
                gear.m_InPlayerInventory ||
                gear.m_ItemLooted)
                return;

            GameObject.Destroy(lampObj);

            DebugHelper.Log("[BiggerTrappers] Removed Kerosene Lamp B");
        }
        //SCENE - DLC
        public static void ModifyPlacedObjectsDLC()
        {
            // If there is PLACED objects, this prevents it to even try to move
            if (ObjectUtilities.SafeHouseAAlreadyConverted())
                return;

            ObjectUtilities.MoveByExactName(
               "GEAR_FilmBoxSepia",
               new Vector3(-1.5839f, 0.8018f, 1.1306f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_FilmBoxColour",
               new Vector3(0.6797f, -0.0041f, 4.7197f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_Salt",
               new Vector3(-2.232f, 1.544f, 0.063f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_CookingOil",
               new Vector3(-2.132f, 1.544f, -0.137f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_OatsTin",
               new Vector3(-2.132f, 1.544f, 0.063f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_Flour",
               new Vector3(-2.332f, 1.544f, 0.063f)
            );
            ObjectUtilities.MoveByExactName(
               "GEAR_Broth",
               new Vector3(-2.332f, 1.544f, 0.063f)
            );
        }
    }

}