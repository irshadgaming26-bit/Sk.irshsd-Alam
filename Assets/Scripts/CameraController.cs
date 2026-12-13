using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Smooth third-person orbit camera supporting both On-Foot (Jadui Mobile)
    /// and Driving (Vehicle) modes with wall-collision avoidance.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        [Header("Targets")]
        public Transform playerTarget;
        public Transform vehicleTarget;
        public TouchCameraArea touchCameraArea;

        [Header("On-Foot Orbit Settings")]
        public float playerDistance = 6.2f;
        public float playerHeightOffset = 1.65f;

        [Header("Vehicle Orbit Settings")]
        public float vehicleDistance = 9.2f;
        public float vehicleHeightOffset = 2.6f;

        [Header("Rotation & Smoothing")]
        public float touchSensitivity = 0.24f;
        public float mouseSensitivity = 2.6f;
        public float minPitch = -15f;
        public float maxPitch = 58f;
        public float followSmooth = 12f;
        public LayerMask collisionLayers = ~0;

        private float _yaw = 0f;
        private float _pitch = 18f;
        private bool _isVehicleMode = false;
        private float _currentDistance;

        private void Awake()
        {
            Instance = this;
            _currentDistance = playerDistance;
        }

        public void SetPlayerTarget(Transform target)
        {
            playerTarget = target;
            _isVehicleMode = false;
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
            }
        }

        public void SetVehicleMode(bool driving, Transform vehicle = null)
        {
            _isVehicleMode = driving;
            vehicleTarget = vehicle;
            if (driving && vehicle != null)
            {
                _yaw = vehicle.eulerAngles.y;
                _pitch = 16f;
            }
        }

        private void LateUpdate()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
                return;

            Transform target = (_isVehicleMode && vehicleTarget != null) ? vehicleTarget : playerTarget;
            if (target == null) return;

            float sensMul = GameManager.Instance != null ? GameManager.Instance.Data.cameraSensitivity : 1f;

            // 1. Mobile Touch Drag Camera
            if (touchCameraArea != null)
            {
                Vector2 touchDelta = touchCameraArea.ConsumeLookDelta();
                _yaw += touchDelta.x * touchSensitivity * sensMul;
                _pitch -= touchDelta.y * touchSensitivity * sensMul;
            }

            // 2. Editor / Desktop Right-Mouse Drag Camera
            if (Input.GetMouseButton(1))
            {
                _yaw += Input.GetAxis("Mouse X") * mouseSensitivity * sensMul;
                _pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity * sensMul;
            }

            // Gently auto-align behind vehicle when driving forward without dragging
            if (_isVehicleMode && vehicleTarget != null && Mathf.Abs(Input.GetAxis("Horizontal")) < 0.05f)
            {
                Rigidbody rb = vehicleTarget.GetComponent<Rigidbody>();
                if (rb != null && rb.velocity.magnitude > 4f && !Input.GetMouseButton(1))
                {
                    float targetYaw = vehicleTarget.eulerAngles.y;
                    _yaw = Mathf.LerpAngle(_yaw, targetYaw, Time.deltaTime * 1.4f);
                }
            }

            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

            float desiredDist = _isVehicleMode ? vehicleDistance : playerDistance;
            float heightOffset = _isVehicleMode ? vehicleHeightOffset : playerHeightOffset;

            Vector3 pivot = target.position + Vector3.up * heightOffset;
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 desiredOffset = rot * new Vector3(0f, 0f, -desiredDist);

            // Prevent camera from clipping inside buildings or Royal Mansion walls
            float safeDist = desiredDist;
            RaycastHit hit;
            if (Physics.SphereCast(pivot, 0.3f, desiredOffset.normalized, out hit, desiredDist, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(target) && hit.transform != target)
                {
                    safeDist = Mathf.Clamp(hit.distance - 0.25f, 1.5f, desiredDist);
                }
            }

            _currentDistance = Mathf.Lerp(_currentDistance, safeDist, Time.deltaTime * followSmooth);
            Vector3 finalPos = pivot + rot * new Vector3(0f, 0f, -_currentDistance);

            transform.position = Vector3.Lerp(transform.position, finalPos, Time.deltaTime * followSmooth);
            transform.LookAt(pivot + Vector3.up * 0.2f);
        }
    }
}
