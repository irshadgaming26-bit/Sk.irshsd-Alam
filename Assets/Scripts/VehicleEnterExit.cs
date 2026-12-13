using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Coordinates entering/exiting drivable vehicles, switching camera & touch HUDs,
    /// and spawning the player's selected Garage vehicle.
    /// </summary>
    public class VehicleEnterExit : MonoBehaviour
    {
        public static VehicleEnterExit Instance { get; private set; }

        public VehicleController ActiveVehicle { get; private set; }
        public Transform garageSpawnPoint;

        private VehicleController _garageSpawnedVehicle;

        private void Awake()
        {
            Instance = this;
        }

        public void ToggleEnterExit()
        {
            if (ActiveVehicle != null)
            {
                ExitVehicle();
                return;
            }

            PlayerController player = PlayerController.Instance;
            if (player != null && player.NearbyVehicle != null)
            {
                EnterVehicle(player.NearbyVehicle);
            }
        }

        public void EnterVehicle(VehicleController vehicle)
        {
            if (vehicle == null || ActiveVehicle != null) return;
            PlayerController player = PlayerController.Instance;
            if (player == null) return;

            ActiveVehicle = vehicle;
            vehicle.SetOccupied(true);
            player.SetDrivingState(true);
            player.transform.SetParent(vehicle.transform);
            player.transform.localPosition = Vector3.zero;

            if (CameraController.Instance != null)
                CameraController.Instance.SetVehicleMode(true, vehicle.transform);

            if (UIManager.Instance != null)
                UIManager.Instance.SetDrivingHUD(true, vehicle);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayVehicleEnter();
        }

        public void ExitVehicle()
        {
            if (ActiveVehicle == null) return;
            PlayerController player = PlayerController.Instance;

            Vector3 exitPos = ActiveVehicle.GetSafeExitPosition();
            float exitYaw = ActiveVehicle.transform.eulerAngles.y;

            ActiveVehicle.SetOccupied(false);
            ActiveVehicle = null;

            if (player != null)
            {
                player.transform.SetParent(null);
                player.SetDrivingState(false);
                player.TeleportTo(exitPos, exitYaw);
            }

            if (CameraController.Instance != null)
                CameraController.Instance.SetVehicleMode(false, null);

            if (UIManager.Instance != null)
                UIManager.Instance.SetDrivingHUD(false, null);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayClick();
        }

        public VehicleController SpawnOrReplaceGarageVehicle(VehicleType type, int paintIndex)
        {
            if (ActiveVehicle != null && ActiveVehicle == _garageSpawnedVehicle)
            {
                ExitVehicle();
            }

            if (_garageSpawnedVehicle != null)
            {
                Destroy(_garageSpawnedVehicle.gameObject);
            }

            Vector3 spawnPos = garageSpawnPoint != null
                ? garageSpawnPoint.position
                : new Vector3(-28f, 0.35f, -12f);

            Quaternion spawnRot = garageSpawnPoint != null
                ? garageSpawnPoint.rotation
                : Quaternion.Euler(0f, 90f, 0f);

            Color paint = CartoonMaterialLibrary.GetVehiclePaintColor(paintIndex);
            _garageSpawnedVehicle = VehicleFactory.SpawnVehicle(type, spawnPos, spawnRot, paint);
            return _garageSpawnedVehicle;
        }
    }
}
