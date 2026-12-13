using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Ensures OpenWorld scene always initializes cleanly with WorldBuilder,
    /// Jadui Mobile Player, CameraController, VehicleEnterExit, MissionManager,
    /// MapManager, and UIManager in proper execution order.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class OpenWorldBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            if (AndroidFullscreen.Instance != null)
                AndroidFullscreen.Instance.ApplyFullscreen();

            // 1. Ensure Camera & CameraController
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                mainCam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
                camGo.AddComponent<AudioListener>();
            }
            if (mainCam.GetComponent<CameraController>() == null)
                mainCam.gameObject.AddComponent<CameraController>();

            // 2. Build Open World
            WorldBuilder wb = GetComponent<WorldBuilder>();
            if (wb == null) wb = gameObject.AddComponent<WorldBuilder>();
            wb.BuildWorldIfNeeded();

            // 3. Ensure Managers
            if (MapManager.Instance == null)
                gameObject.AddComponent<MapManager>();
            if (MissionManager.Instance == null)
                gameObject.AddComponent<MissionManager>();

            VehicleEnterExit vee = GetComponent<VehicleEnterExit>();
            if (vee == null) vee = gameObject.AddComponent<VehicleEnterExit>();
            vee.garageSpawnPoint = wb.garageVehicleSpawnPoint;

            // 4. Ensure Jadui Mobile Player
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player == null)
            {
                GameObject playerGo = new GameObject("JaduiMobilePlayer");
                playerGo.transform.position = new Vector3(0f, 1.0f, -12f);
                player = playerGo.AddComponent<PlayerController>();
            }

            // 5. Ensure Gameplay UIManager
            if (UIManager.Instance == null)
                gameObject.AddComponent<UIManager>();
        }
    }
}
