using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JaduiMobileLife.Editor
{
    /// <summary>
    /// One-click Unity Editor builder that creates all 3 scenes (MainMenu, Loading, OpenWorld),
    /// saves Prefabs (JaduiMobilePlayer, 6 Vehicles, RoyalMansionEstate) and Cartoon Materials,
    /// registers scenes in Build Settings, and configures Android Landscape Fullscreen Player Settings.
    /// </summary>
    public static class JaduiProjectGenerator
    {
        [MenuItem("Tools/JADUI MOBILE LIFE/Generate Complete Project (Scenes, Prefabs & Android Settings)")]
        public static void GenerateAll()
        {
            EnsureFolders();
            ConfigureAndroidPlayerSettings();
            GenerateMaterials();
            GeneratePrefabs();
            GenerateScenes();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog(
                "JADUI MOBILE LIFE",
                "Generated MainMenu, Loading, and OpenWorld scenes, Prefabs, Materials, and Android Landscape Fullscreen settings!\n\nOpen Assets/Scenes/MainMenu.unity and press Play to test.",
                "Awesome!");
        }

        [MenuItem("Tools/JADUI MOBILE LIFE/Apply Android Landscape Fullscreen Settings Only")]
        public static void ConfigureAndroidPlayerSettings()
        {
            PlayerSettings.companyName = "JaduiStudio";
            PlayerSettings.productName = "JADUI MOBILE LIFE";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.jaduimobile.life");

            // Force Landscape Orientation Only (never portrait)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            // Android Fullscreen & Notch Cutout Support
            PlayerSettings.statusBarHidden = true;
            PlayerSettings.Android.startInFullscreen = true;
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;

            // Modern 64-bit Android APK/AAB settings
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            Debug.Log("[JaduiProjectGenerator] Configured Android Landscape Fullscreen PlayerSettings.");
        }

        private static void EnsureFolders()
        {
            string[] folders =
            {
                "Assets/Scenes",
                "Assets/Prefabs",
                "Assets/Materials",
                "Assets/Models",
                "Assets/Textures",
                "Assets/Audio",
                "Assets/UI",
                "Assets/Resources"
            };

            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
            }
        }

        private static void GenerateMaterials()
        {
            CartoonMaterialLibrary.ClearCache();
            SaveMat(CartoonMaterialLibrary.GetSolid("JaduiBlueBody", new Color(0.11f, 0.50f, 0.96f), 0.72f, 0.2f), "Assets/Materials/JaduiBlueBody.mat");
            SaveMat(CartoonMaterialLibrary.GetRoadMaterial(), "Assets/Materials/AsphaltRoad.mat");
            SaveMat(CartoonMaterialLibrary.GetGrassMaterial(), "Assets/Materials/CartoonGrass.mat");
            SaveMat(CartoonMaterialLibrary.GetCheckeredRaceMaterial(), "Assets/Materials/RaceCheckered.mat");
            SaveMat(CartoonMaterialLibrary.GetSolid("RoyalGold", new Color(0.96f, 0.76f, 0.16f), 0.82f, 0.65f), "Assets/Materials/RoyalGold.mat");
        }

        private static void SaveMat(Material mat, string assetPath)
        {
            if (mat == null) return;
            if (AssetDatabase.LoadAssetAtPath<Material>(assetPath) == null)
            {
                AssetDatabase.CreateAsset(mat, assetPath);
            }
        }

        private static void GeneratePrefabs()
        {
            // 1. Jadui Mobile Player Prefab
            GameObject playerObj = new GameObject("JaduiMobilePlayer");
            playerObj.AddComponent<PlayerController>();
            PrefabUtility.SaveAsPrefabAsset(playerObj, "Assets/Prefabs/JaduiMobilePlayer.prefab");
            Object.DestroyImmediate(playerObj);

            // 2. All 6 Vehicle Prefabs
            foreach (VehicleCatalogEntry entry in VehicleFactory.Catalog)
            {
                VehicleController vc = VehicleFactory.SpawnVehicle(
                    entry.type,
                    Vector3.zero,
                    Quaternion.identity,
                    CartoonMaterialLibrary.GetVehiclePaintColor((int)entry.type % 6));

                PrefabUtility.SaveAsPrefabAsset(vc.gameObject, $"Assets/Prefabs/Vehicle_{entry.type}.prefab");
                Object.DestroyImmediate(vc.gameObject);
            }

            // 3. Royal Mansion Estate Prefab
            GameObject mansionWrapper = new GameObject("RoyalMansionWrapper");
            Transform mansion = RoyalMansionBuilder.BuildRoyalMansion(mansionWrapper.transform, Vector3.zero);
            PrefabUtility.SaveAsPrefabAsset(mansion.gameObject, "Assets/Prefabs/RoyalMansionEstate.prefab");
            Object.DestroyImmediate(mansionWrapper);
        }

        private static void GenerateScenes()
        {
            // 1. MainMenu.unity
            Scene mainMenuScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            GameObject menuCtrl = new GameObject("MainMenuController");
            menuCtrl.AddComponent<AndroidFullscreen>();
            menuCtrl.AddComponent<GameManager>();
            menuCtrl.AddComponent<AudioManager>();
            menuCtrl.AddComponent<MainMenuUI>();
            EditorSceneManager.SaveScene(mainMenuScene, "Assets/Scenes/MainMenu.unity");

            // 2. Loading.unity
            Scene loadingScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            GameObject loadCtrl = new GameObject("LoadingController");
            loadCtrl.AddComponent<LoadingScreenUI>();
            EditorSceneManager.SaveScene(loadingScene, "Assets/Scenes/Loading.unity");

            // 3. OpenWorld.unity
            Scene openWorldScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            GameObject bootstrap = new GameObject("OpenWorldManager");
            bootstrap.AddComponent<OpenWorldBootstrap>();

            // Pre-populate world and player inside OpenWorld.unity so it is immediately visible in Scene View!
            WorldBuilder wb = bootstrap.AddComponent<WorldBuilder>();
            wb.BuildWorldIfNeeded();

            GameObject playerObj = new GameObject("JaduiMobilePlayer");
            playerObj.transform.position = new Vector3(0f, 1.0f, -12f);
            playerObj.AddComponent<PlayerController>();

            if (Camera.main != null)
            {
                Camera.main.gameObject.AddComponent<CameraController>();
            }

            EditorSceneManager.SaveScene(openWorldScene, "Assets/Scenes/OpenWorld.unity");

            // Register Build Settings Scenes in exact order
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Loading.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/OpenWorld.unity", true)
            };

            // Open MainMenu by default
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        }
    }
}
