using UnityEngine;

namespace JaduiMobileLife
{
    public interface IInteractable
    {
        string GetInteractPrompt();
        void Interact(PlayerController player);
    }

    /// <summary>
    /// Third-person character controller for Jadui Mobile.
    /// Handles smooth movement, running, jumping, procedural animation,
    /// vehicle proximity detection, and world interaction.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [Header("Movement Settings")]
        public float walkSpeed = 6.5f;
        public float runSpeed = 11.5f;
        public float boostMultiplier = 1.45f;
        public float jumpHeight = 2.1f;
        public float gravity = -24f;
        public float turnSmoothTime = 12f;

        [Header("Interaction")]
        public float interactRadius = 3.2f;

        [Header("References")]
        public MobileJoystick joystick;
        public JaduiCharacterBuilder characterBuilder;

        private CharacterController _cc;
        private Vector3 _velocity;
        private bool _isRunning;
        private float _speedBoostTimer;
        private bool _isDriving;

        public IInteractable NearbyInteractable { get; private set; }
        public VehicleController NearbyVehicle { get; private set; }
        public bool IsRunning => _isRunning;
        public bool IsDriving => _isDriving;
        public bool HasSpeedBoost => _speedBoostTimer > 0f;

        private void Awake()
        {
            Instance = this;
            _cc = GetComponent<CharacterController>();
            _cc.height = 1.85f;
            _cc.radius = 0.38f;
            _cc.center = new Vector3(0f, 0.94f, 0f);
            _cc.stepOffset = 0.4f;

            if (characterBuilder == null)
                characterBuilder = GetComponent<JaduiCharacterBuilder>();
            if (characterBuilder == null)
                characterBuilder = gameObject.AddComponent<JaduiCharacterBuilder>();

            characterBuilder.BuildIfNeeded();
            gameObject.tag = "Player";
        }

        private void Start()
        {
            if (GameManager.Instance != null && GameManager.Instance.Data.hasSavedPosition)
            {
                GameSaveData d = GameManager.Instance.Data;
                TeleportTo(new Vector3(d.playerPosX, Mathf.Max(0.8f, d.playerPosY), d.playerPosZ), d.playerRotY);
            }

            if (CameraController.Instance != null)
            {
                CameraController.Instance.SetPlayerTarget(transform);
            }
        }

        private void Update()
        {
            if (_isDriving) return;
            if (GameManager.Instance != null && GameManager.Instance.IsPaused) return;

            if (_speedBoostTimer > 0f)
                _speedBoostTimer -= Time.deltaTime;

            HandleMovement();
            ScanNearbyTargets();
            HandleKeyboardShortcuts();
        }

        private void HandleMovement()
        {
            float h = joystick != null ? joystick.Horizontal : 0f;
            float v = joystick != null ? joystick.Vertical : 0f;

            // Combine with Keyboard WASD / Arrow keys for Unity Editor playtesting
            float keyH = Input.GetAxisRaw("Horizontal");
            float keyV = Input.GetAxisRaw("Vertical");
            if (Mathf.Abs(keyH) > 0.05f || Mathf.Abs(keyV) > 0.05f)
            {
                h = keyH;
                v = keyV;
            }

            if (Input.GetKey(KeyCode.LeftShift))
            {
                _isRunning = true;
            }

            Vector2 input = new Vector2(h, v);
            float inputMag = Mathf.Clamp01(input.magnitude);

            Transform cam = Camera.main != null ? Camera.main.transform : null;
            Vector3 moveDir = Vector3.zero;

            if (inputMag > 0.05f)
            {
                if (cam != null)
                {
                    Vector3 camForward = cam.forward;
                    camForward.y = 0f;
                    camForward.Normalize();

                    Vector3 camRight = cam.right;
                    camRight.y = 0f;
                    camRight.Normalize();

                    moveDir = (camForward * input.y + camRight * input.x).normalized;
                }
                else
                {
                    moveDir = new Vector3(input.x, 0f, input.y).normalized;
                }

                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSmoothTime);
            }

            float currentSpeed = _isRunning ? runSpeed : walkSpeed;
            if (_speedBoostTimer > 0f) currentSpeed *= boostMultiplier;

            if (_cc.isGrounded && _velocity.y < 0f)
            {
                _velocity.y = -2.5f;
            }

            _velocity.y += gravity * Time.deltaTime;

            Vector3 finalMove = moveDir * (currentSpeed * inputMag) + Vector3.up * _velocity.y;
            _cc.Move(finalMove * Time.deltaTime);

            if (characterBuilder != null)
            {
                characterBuilder.AnimateCharacter(inputMag, _cc.isGrounded, _isRunning || _speedBoostTimer > 0f);
            }
        }

        private void HandleKeyboardShortcuts()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                Jump();

            if (Input.GetKeyDown(KeyCode.E))
                Interact();

            if (Input.GetKeyDown(KeyCode.F) && VehicleEnterExit.Instance != null)
                VehicleEnterExit.Instance.ToggleEnterExit();
        }

        private void ScanNearbyTargets()
        {
            NearbyInteractable = null;
            NearbyVehicle = null;

            Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up * 0.8f, interactRadius);
            float bestInteractDist = float.MaxValue;
            float bestVehicleDist = float.MaxValue;

            foreach (Collider hit in hits)
            {
                if (hit.transform.IsChildOf(transform)) continue;

                VehicleController veh = hit.GetComponentInParent<VehicleController>();
                if (veh != null)
                {
                    float d = Vector3.Distance(transform.position, veh.transform.position);
                    if (d < bestVehicleDist)
                    {
                        bestVehicleDist = d;
                        NearbyVehicle = veh;
                    }
                }

                IInteractable interactable = hit.GetComponentInParent<IInteractable>();
                if (interactable != null)
                {
                    float d = Vector3.Distance(transform.position, hit.transform.position);
                    if (d < bestInteractDist)
                    {
                        bestInteractDist = d;
                        NearbyInteractable = interactable;
                    }
                }
            }
        }

        public void Jump()
        {
            if (_isDriving) return;
            if (_cc.isGrounded)
            {
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
            }
        }

        public void ToggleRun()
        {
            _isRunning = !_isRunning;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        }

        public void SetRunning(bool running)
        {
            _isRunning = running;
        }

        public void ActivateSpeedBoost(float duration = 18f)
        {
            _speedBoostTimer = duration;
        }

        public void Interact()
        {
            if (_isDriving) return;
            if (NearbyInteractable != null)
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
                NearbyInteractable.Interact(this);
            }
        }

        public void SetDrivingState(bool driving)
        {
            _isDriving = driving;
            _cc.enabled = !driving;
            if (characterBuilder != null && characterBuilder.visualRoot != null)
            {
                characterBuilder.visualRoot.gameObject.SetActive(!driving);
            }
        }

        public void TeleportTo(Vector3 position, float yawDegrees = 0f)
        {
            bool wasEnabled = _cc.enabled;
            _cc.enabled = false;
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);
            _velocity = Vector3.zero;
            _cc.enabled = wasEnabled;
        }
    }
}
