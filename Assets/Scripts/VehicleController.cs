using System.Collections.Generic;
using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Mobile-optimized arcade 3D vehicle controller supporting Cars, Sports Cars, SUVs,
    /// Motorcycles, Scooters, and Trucks with smooth steering, upright stability,
    /// visual wheel rotation, lean physics, and collision damage feedback.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("Vehicle Identity & Stats")]
        public VehicleType vehicleType = VehicleType.CityCar;
        public string displayName = "City Car";
        public float maxForwardSpeed = 24f;
        public float maxReverseSpeed = 9f;
        public float acceleration = 18f;
        public float brakingPower = 30f;
        public float turnSpeed = 95f;
        public float maxHealth = 100f;
        public float currentHealth = 100f;
        public bool isTwoWheeler = false;

        [Header("Visual Rig")]
        public Transform visualBody;
        public Transform exitPointLeft;
        public Transform exitPointRight;
        public List<Transform> frontWheels = new List<Transform>();
        public List<Transform> rearWheels = new List<Transform>();
        public List<Renderer> paintableRenderers = new List<Renderer>();

        private Rigidbody _rb;
        private bool _isOccupied;
        private float _steerInput;
        private float _throttleInput;
        private bool _isBraking;
        private float _wheelSpinAngle;
        private float _damageFlashTimer;

        // Touch UI Input state set by UIManager
        private float _uiThrottle;
        private float _uiBrake;
        private float _uiSteer;

        public bool IsOccupied => _isOccupied;
        public float CurrentSpeedKmh => _rb != null ? _rb.velocity.magnitude * 3.6f : 0f;
        public float HealthNormalized => maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 1f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.mass = vehicleType == VehicleType.Truck ? 2200f : (isTwoWheeler ? 240f : 1150f);
            _rb.drag = 0.35f;
            _rb.angularDrag = 4.0f;
            _rb.centerOfMass = new Vector3(0f, -0.45f, 0f);
            _rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            currentHealth = maxHealth;
            gameObject.tag = "Vehicle";
        }

        public void SetOccupied(bool occupied)
        {
            _isOccupied = occupied;
            if (!occupied)
            {
                _uiThrottle = 0f;
                _uiBrake = 0f;
                _uiSteer = 0f;
                _throttleInput = 0f;
                _steerInput = 0f;
                _isBraking = false;
            }
        }

        public void SetTouchInputs(float throttle, float brake, float steer)
        {
            _uiThrottle = Mathf.Clamp01(throttle);
            _uiBrake = Mathf.Clamp01(brake);
            _uiSteer = Mathf.Clamp(steer, -1f, 1f);
        }

        public void RepairFull()
        {
            currentHealth = maxHealth;
        }

        public void ApplyPaint(Color color)
        {
            foreach (Renderer r in paintableRenderers)
            {
                if (r != null && r.material != null)
                {
                    r.material.color = color;
                }
            }
        }

        private void Update()
        {
            if (_damageFlashTimer > 0f)
            {
                _damageFlashTimer -= Time.deltaTime;
            }

            if (_isOccupied && (GameManager.Instance == null || !GameManager.Instance.IsPaused))
            {
                ReadInputs();
            }

            AnimateVisuals();
        }

        private void ReadInputs()
        {
            float keyV = Input.GetAxisRaw("Vertical");
            float keyH = Input.GetAxisRaw("Horizontal");
            bool keyBrake = Input.GetKey(KeyCode.Space);

            float netThrottle = _uiThrottle - _uiBrake;
            if (Mathf.Abs(keyV) > 0.05f) netThrottle = keyV;

            float netSteer = _uiSteer;
            if (Mathf.Abs(keyH) > 0.05f) netSteer = keyH;

            _throttleInput = Mathf.Clamp(netThrottle, -1f, 1f);
            _steerInput = Mathf.Clamp(netSteer, -1f, 1f);
            _isBraking = keyBrake;
        }

        private void FixedUpdate()
        {
            if (!_isOccupied)
            {
                // Keep parked vehicles gently settled
                Vector3 vel = _rb.velocity;
                vel.x *= 0.92f;
                vel.z *= 0.92f;
                _rb.velocity = vel;
                return;
            }

            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
                return;

            bool grounded = Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, 1.35f);

            float speedDamageFactor = currentHealth < 25f ? 0.65f : 1f;
            float forwardSpeed = Vector3.Dot(_rb.velocity, transform.forward);

            if (grounded)
            {
                if (_isBraking)
                {
                    Vector3 horiz = new Vector3(_rb.velocity.x, 0f, _rb.velocity.z);
                    Vector3 braked = Vector3.MoveTowards(horiz, Vector3.zero, brakingPower * Time.fixedDeltaTime);
                    _rb.velocity = new Vector3(braked.x, _rb.velocity.y, braked.z);
                }
                else if (Mathf.Abs(_throttleInput) > 0.05f)
                {
                    float targetMax = (_throttleInput > 0 ? maxForwardSpeed : maxReverseSpeed) * speedDamageFactor;
                    float accelRate = acceleration * speedDamageFactor;

                    if (_throttleInput > 0f && forwardSpeed < targetMax)
                    {
                        _rb.AddForce(transform.forward * (_throttleInput * accelRate), ForceMode.Acceleration);
                    }
                    else if (_throttleInput < 0f && forwardSpeed > -targetMax)
                    {
                        _rb.AddForce(transform.forward * (_throttleInput * accelRate * 0.75f), ForceMode.Acceleration);
                    }
                }
                else
                {
                    // Gentle rolling friction when coasting
                    Vector3 horiz = new Vector3(_rb.velocity.x, 0f, _rb.velocity.z);
                    Vector3 damped = Vector3.MoveTowards(horiz, Vector3.zero, 4.5f * Time.fixedDeltaTime);
                    _rb.velocity = new Vector3(damped.x, _rb.velocity.y, damped.z);
                }

                // Speed-scaled steering
                float speedAbs = Mathf.Abs(forwardSpeed);
                if (speedAbs > 0.35f)
                {
                    float dirSign = forwardSpeed >= -0.1f ? 1f : -1f;
                    float steerAuthority = Mathf.Clamp01(speedAbs / 5f);
                    float turnDelta = _steerInput * turnSpeed * steerAuthority * dirSign * Time.fixedDeltaTime;
                    Quaternion deltaRot = Quaternion.Euler(0f, turnDelta, 0f);
                    _rb.MoveRotation(_rb.rotation * deltaRot);
                }

                // Kill excessive lateral drift for crisp mobile arcade handling
                Vector3 lateralVel = Vector3.Project(_rb.velocity, transform.right);
                _rb.AddForce(-lateralVel * 7.5f, ForceMode.Acceleration);
            }
        }

        private void AnimateVisuals()
        {
            float forwardSpeed = _rb != null ? Vector3.Dot(_rb.velocity, transform.forward) : 0f;
            _wheelSpinAngle += forwardSpeed * 180f * Time.deltaTime;
            float steerVisAngle = _steerInput * 28f;

            foreach (Transform fw in frontWheels)
            {
                if (fw != null)
                {
                    fw.localRotation = Quaternion.Euler(0f, steerVisAngle, 0f) * Quaternion.Euler(_wheelSpinAngle, 0f, 0f);
                }
            }

            foreach (Transform rw in rearWheels)
            {
                if (rw != null)
                {
                    rw.localRotation = Quaternion.Euler(_wheelSpinAngle, 0f, 0f);
                }
            }

            if (visualBody != null)
            {
                float leanTarget = isTwoWheeler
                    ? -_steerInput * Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 10f) * 22f
                    : -_steerInput * Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 16f) * 4.5f;

                float pitchTarget = _throttleInput * -2.2f;
                Quaternion targetLocalRot = Quaternion.Euler(pitchTarget, 0f, leanTarget);
                visualBody.localRotation = Quaternion.Slerp(visualBody.localRotation, targetLocalRot, Time.deltaTime * 8f);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!_isOccupied) return;

            float impact = collision.relativeVelocity.magnitude;
            if (impact > 7.5f)
            {
                float dmg = (impact - 6f) * 2.2f;
                currentHealth = Mathf.Max(10f, currentHealth - dmg);
                _damageFlashTimer = 0.25f;

                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayBump();

                if (UIManager.Instance != null)
                    UIManager.Instance.ShowToast($"Vehicle Bump! Health: {Mathf.RoundToInt(currentHealth)}%");
            }
        }

        public Vector3 GetSafeExitPosition()
        {
            if (exitPointLeft != null && !Physics.CheckSphere(exitPointLeft.position + Vector3.up * 0.9f, 0.45f))
                return exitPointLeft.position;
            if (exitPointRight != null && !Physics.CheckSphere(exitPointRight.position + Vector3.up * 0.9f, 0.45f))
                return exitPointRight.position;

            return transform.position - transform.right * 2.4f + Vector3.up * 0.4f;
        }
    }
}
