using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Handles trigger collision for mission checkpoints & collection items,
    /// supporting both walking Jadui Mobile player and driven Vehicles.
    /// </summary>
    public class MissionTrigger : MonoBehaviour
    {
        private MissionManager _manager;
        private bool _requireVehicle;
        private bool _isCollection;
        private bool _triggered;

        public void InitializeStep(MissionManager manager, bool requireVehicle)
        {
            _manager = manager;
            _requireVehicle = requireVehicle;
            _isCollection = false;
        }

        public void InitializeCollection(MissionManager manager)
        {
            _manager = manager;
            _requireVehicle = false;
            _isCollection = true;
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, 70f * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_triggered || _manager == null) return;

            bool isPlayer = other.CompareTag("Player") || other.GetComponentInParent<PlayerController>() != null;
            VehicleController veh = other.GetComponentInParent<VehicleController>();
            bool isOccupiedVehicle = veh != null && veh.IsOccupied;

            if (!isPlayer && !isOccupiedVehicle) return;

            if (_requireVehicle && !isOccupiedVehicle)
            {
                if (UIManager.Instance != null)
                    UIManager.Instance.ShowToast("Get inside a vehicle to hit this driving checkpoint!");
                return;
            }

            _triggered = true;
            _manager.OnStepTriggerReached(this);
        }
    }
}
