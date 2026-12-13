using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JaduiMobileLife
{
    /// <summary>
    /// Complete landscape mobile gameplay UI:
    /// - Safe-area responsive HUD
    /// - Left virtual joystick + Right touch camera drag area
    /// - Jump, Run, Interact, Enter/Exit Vehicle, Map, Pause buttons
    /// - Driving controls (Gas, Brake/Reverse, Left/Right Steer, Speedometer, Vehicle Health)
    /// - Interactive Pause, Settings, Missions, Garage, Shop, World Map & Mission Complete modals
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        private RectTransform _safeAreaRoot;
        private Font _font;

        // HUD References
        private Text _coinsText;
        private Text _missionText;
        private Text _toastText;
        private float _toastTimer;

        private GameObject _onFootControls;
        private GameObject _drivingControls;
        private Button _interactButton;
        private Text _interactBtnText;
        private Button _enterExitButton;
        private Text _enterExitBtnText;
        private Image _runBtnImage;

        private Text _speedText;
        private Image _vehHealthFill;

        // Touch driving inputs
        private bool _gasPressed;
        private bool _brakePressed;
        private bool _steerLeftPressed;
        private bool _steerRightPressed;

        // Minimap Player & Waypoint Dots
        private RectTransform _miniPlayerDot;
        private RectTransform _miniWaypointDot;

        // Modals
        private GameObject _pausePanel;
        private GameObject _settingsPanel;
        private GameObject _missionsPanel;
        private GameObject _garagePanel;
        private GameObject _shopPanel;
        private GameObject _mapPanel;
        private GameObject _missionCompletePanel;

        private Text _completeTitleText;
        private Text _completeRewardText;
        private Text _qualityLabel;
        private RectTransform _fullMapPlayerDot;
        private RectTransform _fullMapWaypointDot;

        private void Awake()
        {
            Instance = this;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        private void Start()
        {
            BuildFullGameplayUI();
            SubscribeEvents();
            RefreshCoins();
            RefreshMissionDisplay();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnCoinsChanged -= OnCoinsUpdated;
            if (MissionManager.Instance != null)
                MissionManager.Instance.OnMissionStateChanged -= RefreshMissionDisplay;
        }

        private void SubscribeEvents()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnCoinsChanged += OnCoinsUpdated;
            if (MissionManager.Instance != null)
                MissionManager.Instance.OnMissionStateChanged += RefreshMissionDisplay;
        }

        private void OnCoinsUpdated(int newCoins)
        {
            if (_coinsText != null) _coinsText.text = $"COINS: {newCoins}";
        }

        private void RefreshCoins()
        {
            int c = GameManager.Instance != null ? GameManager.Instance.Data.coins : 250;
            OnCoinsUpdated(c);
        }

        public void ShowToast(string message, float duration = 2.6f)
        {
            if (_toastText == null) return;
            _toastText.text = message;
            _toastText.gameObject.SetActive(true);
            _toastTimer = duration;
        }

        public void SetDrivingHUD(bool driving, VehicleController vehicle)
        {
            if (_onFootControls != null) _onFootControls.SetActive(!driving);
            if (_drivingControls != null) _drivingControls.SetActive(driving);

            _gasPressed = false;
            _brakePressed = false;
            _steerLeftPressed = false;
            _steerRightPressed = false;

            if (_enterExitBtnText != null)
            {
                _enterExitBtnText.text = driving ? "EXIT\nCAR" : "ENTER";
            }
        }

        public void ShowMissionComplete(MissionDefinition finished)
        {
            if (_missionCompletePanel == null) return;
            if (_completeTitleText != null) _completeTitleText.text = finished.title;
            if (_completeRewardText != null) _completeRewardText.text = $"+{finished.rewardCoins} MAGIC COINS!";
            _missionCompletePanel.SetActive(true);
        }

        private void Update()
        {
            UpdateSafeArea();

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && _toastText != null)
                    _toastText.gameObject.SetActive(false);
            }

            UpdateContextButtons();
            UpdateDrivingTelemetry();
            UpdateMapMarkers();
            UpdateMissionTimerText();

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        private void UpdateSafeArea()
        {
            if (_safeAreaRoot == null) return;
            Rect safe = Screen.safeArea;
            if (Screen.width > 0 && Screen.height > 0)
            {
                _safeAreaRoot.anchorMin = new Vector2(safe.x / Screen.width, safe.y / Screen.height);
                _safeAreaRoot.anchorMax = new Vector2((safe.x + safe.width) / Screen.width, (safe.y + safe.height) / Screen.height);
            }
        }

        private void UpdateContextButtons()
        {
            PlayerController player = PlayerController.Instance;
            VehicleEnterExit vee = VehicleEnterExit.Instance;
            bool isDriving = vee != null && vee.ActiveVehicle != null;

            if (_enterExitButton != null)
            {
                bool canEnter = !isDriving && player != null && player.NearbyVehicle != null;
                _enterExitButton.gameObject.SetActive(isDriving || canEnter);
                if (_enterExitBtnText != null)
                    _enterExitBtnText.text = isDriving ? "EXIT" : "DRIVE";
            }

            if (_interactButton != null)
            {
                bool canInteract = !isDriving && player != null && player.NearbyInteractable != null;
                _interactButton.gameObject.SetActive(canInteract);
                if (canInteract && _interactBtnText != null)
                    _interactBtnText.text = player.NearbyInteractable.GetInteractPrompt().ToUpper();
            }

            if (_runBtnImage != null && player != null)
            {
                _runBtnImage.color = player.IsRunning
                    ? new Color(0.18f, 0.85f, 0.42f, 0.92f)
                    : new Color(0.15f, 0.52f, 0.92f, 0.85f);
            }
        }

        private void UpdateDrivingTelemetry()
        {
            VehicleController veh = VehicleEnterExit.Instance != null ? VehicleEnterExit.Instance.ActiveVehicle : null;
            if (veh == null) return;

            float steer = (_steerRightPressed ? 1f : 0f) - (_steerLeftPressed ? 1f : 0f);
            veh.SetTouchInputs(_gasPressed ? 1f : 0f, _brakePressed ? 1f : 0f, steer);

            if (_speedText != null)
                _speedText.text = $"{Mathf.RoundToInt(veh.CurrentSpeedKmh)} KM/H\n{veh.displayName}";

            if (_vehHealthFill != null)
                _vehHealthFill.rectTransform.anchorMax = new Vector2(veh.HealthNormalized, 1f);
        }

        private void UpdateMissionTimerText()
        {
            if (MissionManager.Instance == null || _missionText == null) return;
            MissionDefinition active = MissionManager.Instance.ActiveMission;
            if (active != null && active.timeLimitSeconds > 0f)
            {
                _missionText.text = $"{MissionManager.Instance.GetCurrentObjectiveText()}  [{Mathf.CeilToInt(MissionManager.Instance.RemainingTime)}s]";
            }
        }

        private void RefreshMissionDisplay()
        {
            if (_missionText == null || MissionManager.Instance == null) return;
            _missionText.text = MissionManager.Instance.GetCurrentObjectiveText();
        }

        private void UpdateMapMarkers()
        {
            if (MapManager.Instance == null) return;

            Vector3 trackPos = Vector3.zero;
            if (VehicleEnterExit.Instance != null && VehicleEnterExit.Instance.ActiveVehicle != null)
                trackPos = VehicleEnterExit.Instance.ActiveVehicle.transform.position;
            else if (PlayerController.Instance != null)
                trackPos = PlayerController.Instance.transform.position;

            Vector2 norm = MapManager.Instance.WorldToNormalizedMap(trackPos);

            if (_miniPlayerDot != null)
            {
                _miniPlayerDot.anchorMin = norm;
                _miniPlayerDot.anchorMax = norm;
            }
            if (_fullMapPlayerDot != null)
            {
                _fullMapPlayerDot.anchorMin = norm;
                _fullMapPlayerDot.anchorMax = norm;
            }

            bool hasWp = MapManager.Instance.HasWaypoint;
            Vector2 wpNorm = hasWp ? MapManager.Instance.WorldToNormalizedMap(MapManager.Instance.WaypointPosition) : Vector2.zero;

            if (_miniWaypointDot != null)
            {
                _miniWaypointDot.gameObject.SetActive(hasWp);
                _miniWaypointDot.anchorMin = wpNorm;
                _miniWaypointDot.anchorMax = wpNorm;
            }
            if (_fullMapWaypointDot != null)
            {
                _fullMapWaypointDot.gameObject.SetActive(hasWp);
                _fullMapWaypointDot.anchorMin = wpNorm;
                _fullMapWaypointDot.anchorMax = wpNorm;
            }
        }

        private void BuildFullGameplayUI()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject canvasGo = new GameObject("GameplayHUDCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // 1. Right-side invisible touch camera drag pad (behind buttons)
            GameObject touchCamGo = new GameObject("TouchCameraDragArea");
            touchCamGo.transform.SetParent(canvasGo.transform, false);
            RectTransform camRt = touchCamGo.AddComponent<RectTransform>();
            SetRect(camRt, new Vector2(0.35f, 0f), Vector2.one);
            Image camTouchImg = touchCamGo.AddComponent<Image>();
            camTouchImg.color = new Color(0f, 0f, 0f, 0.001f);
            TouchCameraArea touchCam = touchCamGo.AddComponent<TouchCameraArea>();
            if (CameraController.Instance != null)
                CameraController.Instance.touchCameraArea = touchCam;

            // 2. Safe-area container
            _safeAreaRoot = CreatePanel("SafeAreaRoot", canvasGo.transform, Vector2.zero, Vector2.one, Color.clear);

            // Top-Left: Coins + Mission Status + Compact Minimap
            RectTransform miniMapBox = CreatePanel("MiniMapBox", _safeAreaRoot, new Vector2(0.015f, 0.72f), new Vector2(0.145f, 0.96f), new Color(0.08f, 0.22f, 0.42f, 0.85f));
            CreatePanel("MiniRiver", miniMapBox, new Vector2(0.62f, 0f), new Vector2(0.70f, 1f), new Color(0.15f, 0.72f, 0.95f, 0.9f));
            CreatePanel("MiniMansion", miniMapBox, new Vector2(0.74f, 0.40f), new Vector2(0.92f, 0.60f), new Color(1f, 0.84f, 0.16f));
            _miniWaypointDot = CreatePanel("MiniWaypoint", miniMapBox, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.2f, 1f, 0.4f));
            _miniWaypointDot.sizeDelta = new Vector2(14, 14);
            _miniWaypointDot.gameObject.SetActive(false);

            _miniPlayerDot = CreatePanel("MiniPlayer", miniMapBox, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
            _miniPlayerDot.sizeDelta = new Vector2(14, 14);

            RectTransform topInfo = CreatePanel("TopInfo", _safeAreaRoot, new Vector2(0.16f, 0.83f), new Vector2(0.62f, 0.96f), new Color(0.05f, 0.12f, 0.28f, 0.76f));
            _coinsText = CreateText("CoinsText", topInfo, "COINS: 250", 26, FontStyle.Bold, new Color(1f, 0.86f, 0.20f), TextAnchor.MiddleLeft);
            SetRect(_coinsText.rectTransform, new Vector2(0.03f, 0.48f), new Vector2(0.45f, 0.96f));

            _missionText = CreateText("MissionText", topInfo, "Free Roam: Explore Jadui World!", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetRect(_missionText.rectTransform, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.50f));

            // Top-Right: Map, Missions, Garage, Pause buttons
            CreateHudButton(_safeAreaRoot, "MAP", new Color(0.18f, 0.66f, 0.92f), new Vector2(0.64f, 0.86f), new Vector2(0.72f, 0.96f), OpenMapPanel);
            CreateHudButton(_safeAreaRoot, "MISSIONS", new Color(0.96f, 0.58f, 0.14f), new Vector2(0.73f, 0.86f), new Vector2(0.83f, 0.96f), OpenMissionsPanel);
            CreateHudButton(_safeAreaRoot, "GARAGE", new Color(0.22f, 0.52f, 0.96f), new Vector2(0.84f, 0.86f), new Vector2(0.92f, 0.96f), OpenGaragePanel);
            CreateHudButton(_safeAreaRoot, "||", new Color(0.86f, 0.24f, 0.28f), new Vector2(0.93f, 0.86f), new Vector2(0.985f, 0.96f), TogglePause);

            // Center Toast Banner
            _toastText = CreateText("ToastText", _safeAreaRoot, "", 28, FontStyle.Bold, new Color(1f, 0.95f, 0.35f), TextAnchor.MiddleCenter);
            SetRect(_toastText.rectTransform, new Vector2(0.25f, 0.73f), new Vector2(0.75f, 0.82f));
            _toastText.gameObject.SetActive(false);

            // 3. On-Foot Controls
            _onFootControls = CreatePanel("OnFootControls", _safeAreaRoot, Vector2.zero, Vector2.one, Color.clear).gameObject;
            BuildOnFootControls(_onFootControls.transform);

            // 4. Driving Controls
            _drivingControls = CreatePanel("DrivingControls", _safeAreaRoot, Vector2.zero, Vector2.one, Color.clear).gameObject;
            BuildDrivingControls(_drivingControls.transform);
            _drivingControls.SetActive(false);

            // 5. Shared Context Enter/Exit Vehicle Button (Bottom-Right upper slot)
            _enterExitButton = CreateHudButton(_safeAreaRoot, "DRIVE", new Color(0.98f, 0.64f, 0.12f), new Vector2(0.74f, 0.28f), new Vector2(0.84f, 0.44f), () =>
            {
                if (VehicleEnterExit.Instance != null) VehicleEnterExit.Instance.ToggleEnterExit();
            });
            _enterExitBtnText = _enterExitButton.GetComponentInChildren<Text>();
            _enterExitButton.gameObject.SetActive(false);

            // 6. Modals
            BuildPausePanel();
            BuildSettingsPanel();
            BuildMissionsPanel();
            BuildGaragePanel();
            BuildShopPanel();
            BuildMapPanel();
            BuildMissionCompletePanel();
        }

        private void BuildOnFootControls(Transform parent)
        {
            // Left Virtual Joystick
            RectTransform joyBg = CreatePanel("JoystickBg", parent, new Vector2(0.03f, 0.06f), new Vector2(0.03f, 0.06f), new Color(1f, 1f, 1f, 0.20f));
            joyBg.pivot = Vector2.zero;
            joyBg.sizeDelta = new Vector2(230f, 230f);

            RectTransform joyHandle = CreatePanel("JoystickHandle", joyBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.20f, 0.68f, 1f, 0.88f));
            joyHandle.sizeDelta = new Vector2(96f, 96f);

            MobileJoystick joystick = joyBg.gameObject.AddComponent<MobileJoystick>();
            joystick.background = joyBg;
            joystick.handle = joyHandle;

            if (PlayerController.Instance != null)
                PlayerController.Instance.joystick = joystick;

            // Right Action Buttons: JUMP, RUN, INTERACT
            CreateHudButton(parent, "JUMP", new Color(0.18f, 0.78f, 0.42f, 0.90f), new Vector2(0.86f, 0.07f), new Vector2(0.97f, 0.26f), () =>
            {
                if (PlayerController.Instance != null) PlayerController.Instance.Jump();
            });

            Button runBtn = CreateHudButton(parent, "RUN", new Color(0.15f, 0.52f, 0.92f, 0.85f), new Vector2(0.74f, 0.07f), new Vector2(0.84f, 0.22f), () =>
            {
                if (PlayerController.Instance != null) PlayerController.Instance.ToggleRun();
            });
            _runBtnImage = runBtn.GetComponent<Image>();

            _interactButton = CreateHudButton(parent, "INTERACT", new Color(0.96f, 0.72f, 0.16f, 0.92f), new Vector2(0.85f, 0.29f), new Vector2(0.97f, 0.44f), () =>
            {
                if (PlayerController.Instance != null) PlayerController.Instance.Interact();
            });
            _interactBtnText = _interactButton.GetComponentInChildren<Text>();
            _interactButton.gameObject.SetActive(false);
        }

        private void BuildDrivingControls(Transform parent)
        {
            // Left: Steer Left & Steer Right
            CreateHoldButton(parent, "< LEFT", new Color(0.16f, 0.48f, 0.90f, 0.85f), new Vector2(0.03f, 0.08f), new Vector2(0.14f, 0.26f), p => _steerLeftPressed = p);
            CreateHoldButton(parent, "RIGHT >", new Color(0.16f, 0.48f, 0.90f, 0.85f), new Vector2(0.16f, 0.08f), new Vector2(0.27f, 0.26f), p => _steerRightPressed = p);

            // Right: Gas & Brake/Reverse
            CreateHoldButton(parent, "GAS", new Color(0.18f, 0.80f, 0.38f, 0.90f), new Vector2(0.86f, 0.07f), new Vector2(0.97f, 0.27f), p => _gasPressed = p);
            CreateHoldButton(parent, "BRAKE", new Color(0.88f, 0.24f, 0.24f, 0.90f), new Vector2(0.74f, 0.07f), new Vector2(0.84f, 0.24f), p => _brakePressed = p);

            // Speedometer & Health bar (Bottom Center)
            RectTransform dash = CreatePanel("SpeedDash", parent, new Vector2(0.38f, 0.04f), new Vector2(0.62f, 0.18f), new Color(0.06f, 0.12f, 0.26f, 0.82f));
            _speedText = CreateText("SpeedText", dash, "0 KM/H", 24, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetRect(_speedText.rectTransform, new Vector2(0.05f, 0.30f), new Vector2(0.95f, 0.95f));

            RectTransform hpBg = CreatePanel("VehHealthBg", dash, new Vector2(0.10f, 0.10f), new Vector2(0.90f, 0.24f), new Color(0.2f, 0.2f, 0.25f));
            RectTransform hpFillRt = CreatePanel("VehHealthFill", hpBg, Vector2.zero, Vector2.one, new Color(0.2f, 0.88f, 0.42f));
            _vehHealthFill = hpFillRt.GetComponent<Image>();
        }

        private void BuildPausePanel()
        {
            _pausePanel = CreatePanel("PausePanel", _safeAreaRoot, new Vector2(0.30f, 0.18f), new Vector2(0.70f, 0.84f), new Color(0.06f, 0.14f, 0.34f, 0.96f)).gameObject;
            Text h = CreateText("Header", _pausePanel.transform, "GAME PAUSED", 40, FontStyle.Bold, new Color(1f, 0.9f, 0.25f), TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.1f, 0.80f), new Vector2(0.9f, 0.95f));

            CreateHudButton(_pausePanel.transform, "RESUME", new Color(0.16f, 0.78f, 0.36f), new Vector2(0.14f, 0.60f), new Vector2(0.86f, 0.74f), TogglePause);
            CreateHudButton(_pausePanel.transform, "SAVE PROGRESS", new Color(0.16f, 0.56f, 0.96f), new Vector2(0.14f, 0.43f), new Vector2(0.86f, 0.57f), () =>
            {
                if (GameManager.Instance != null && PlayerController.Instance != null)
                {
                    GameManager.Instance.SavePlayerTransform(PlayerController.Instance.transform);
                    ShowToast("Game Progress Saved!");
                }
            });
            CreateHudButton(_pausePanel.transform, "SETTINGS", new Color(0.36f, 0.45f, 0.65f), new Vector2(0.14f, 0.26f), new Vector2(0.86f, 0.40f), () =>
            {
                _pausePanel.SetActive(false);
                _settingsPanel.SetActive(true);
            });
            CreateHudButton(_pausePanel.transform, "MAIN MENU", new Color(0.86f, 0.24f, 0.26f), new Vector2(0.14f, 0.08f), new Vector2(0.86f, 0.22f), () =>
            {
                if (GameManager.Instance != null) GameManager.Instance.ReturnToMainMenu();
            });

            _pausePanel.SetActive(false);
        }

        private void BuildSettingsPanel()
        {
            _settingsPanel = CreatePanel("SettingsPanel", _safeAreaRoot, new Vector2(0.20f, 0.14f), new Vector2(0.80f, 0.86f), new Color(0.06f, 0.14f, 0.34f, 0.96f)).gameObject;
            Text h = CreateText("Header", _settingsPanel.transform, "SETTINGS", 38, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.1f, 0.82f), new Vector2(0.9f, 0.95f));

            string[] qNames = { "Low", "Medium", "High" };
            int q = GameManager.Instance != null ? GameManager.Instance.Data.qualityLevel : 1;
            _qualityLabel = CreateText("QLabel", _settingsPanel.transform, $"Graphics Quality: {qNames[Mathf.Clamp(q, 0, 2)]}", 28, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetRect(_qualityLabel.rectTransform, new Vector2(0.08f, 0.60f), new Vector2(0.55f, 0.74f));

            CreateHudButton(_settingsPanel.transform, "LOW", new Color(0.3f, 0.5f, 0.7f), new Vector2(0.56f, 0.60f), new Vector2(0.68f, 0.73f), () => SetQ(0, qNames));
            CreateHudButton(_settingsPanel.transform, "MED", new Color(0.2f, 0.62f, 0.92f), new Vector2(0.70f, 0.60f), new Vector2(0.82f, 0.73f), () => SetQ(1, qNames));
            CreateHudButton(_settingsPanel.transform, "HIGH", new Color(0.18f, 0.78f, 0.42f), new Vector2(0.84f, 0.60f), new Vector2(0.95f, 0.73f), () => SetQ(2, qNames));

            CreateHudButton(_settingsPanel.transform, "BACK", new Color(0.16f, 0.78f, 0.36f), new Vector2(0.35f, 0.10f), new Vector2(0.65f, 0.24f), () =>
            {
                _settingsPanel.SetActive(false);
                _pausePanel.SetActive(true);
            });

            _settingsPanel.SetActive(false);
        }

        private void SetQ(int level, string[] qNames)
        {
            if (GameManager.Instance != null) GameManager.Instance.SetQualityLevel(level);
            if (_qualityLabel != null) _qualityLabel.text = $"Graphics Quality: {qNames[level]}";
        }

        private void BuildMissionsPanel()
        {
            _missionsPanel = CreatePanel("MissionsPanel", _safeAreaRoot, new Vector2(0.10f, 0.08f), new Vector2(0.90f, 0.92f), new Color(0.06f, 0.14f, 0.34f, 0.96f)).gameObject;
            RefreshMissionsPanelContents();
            _missionsPanel.SetActive(false);
        }

        private void RefreshMissionsPanelContents()
        {
            foreach (Transform child in _missionsPanel.transform) Destroy(child.gameObject);

            Text h = CreateText("Header", _missionsPanel.transform, "MISSIONS & LIFE SIMULATOR", 36, FontStyle.Bold, new Color(1f, 0.90f, 0.25f), TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.1f, 0.87f), new Vector2(0.9f, 0.97f));

            if (MissionManager.Instance != null)
            {
                List<MissionDefinition> list = MissionManager.Instance.Missions;
                for (int i = 0; i < list.Count; i++)
                {
                    MissionDefinition m = list[i];
                    int row = i / 2;
                    int col = i % 2;
                    float xMin = col == 0 ? 0.03f : 0.51f;
                    float xMax = col == 0 ? 0.49f : 0.97f;
                    float yMax = 0.83f - row * 0.23f;
                    float yMin = yMax - 0.20f;

                    RectTransform card = CreatePanel("MCard_" + m.missionId, _missionsPanel.transform, new Vector2(xMin, yMin), new Vector2(xMax, yMax), new Color(0.12f, 0.24f, 0.48f));
                    bool done = GameManager.Instance != null && GameManager.Instance.IsMissionCompleted(m.missionId);
                    bool isActive = MissionManager.Instance.ActiveMission == m;

                    string status = isActive ? " [ACTIVE]" : (done ? " [DONE]" : "");
                    Text info = CreateText("Info", card, $"[{m.category}] {m.title}{status}\nReward: {m.rewardCoins} Coins", 20, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                    SetRect(info.rectTransform, new Vector2(0.04f, 0.10f), new Vector2(0.68f, 0.90f));

                    CreateHudButton(card, isActive ? "STOP" : "START", isActive ? new Color(0.86f, 0.26f, 0.26f) : new Color(0.18f, 0.78f, 0.36f),
                        new Vector2(0.70f, 0.18f), new Vector2(0.96f, 0.82f), () =>
                        {
                            if (isActive) MissionManager.Instance.CancelActiveMission();
                            else MissionManager.Instance.StartMission(m.missionId);
                            _missionsPanel.SetActive(false);
                        });
                }
            }

            CreateHudButton(_missionsPanel.transform, "CLOSE", new Color(0.86f, 0.28f, 0.28f), new Vector2(0.38f, 0.03f), new Vector2(0.62f, 0.12f), () => _missionsPanel.SetActive(false));
        }

        private void BuildGaragePanel()
        {
            _garagePanel = CreatePanel("GaragePanel", _safeAreaRoot, new Vector2(0.10f, 0.08f), new Vector2(0.90f, 0.92f), new Color(0.06f, 0.14f, 0.34f, 0.96f)).gameObject;
            RefreshGaragePanelContents();
            _garagePanel.SetActive(false);
        }

        private void RefreshGaragePanelContents()
        {
            foreach (Transform child in _garagePanel.transform) Destroy(child.gameObject);

            Text h = CreateText("Header", _garagePanel.transform, "CITY GARAGE & VEHICLE SPAWNER", 36, FontStyle.Bold, new Color(1f, 0.90f, 0.25f), TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.1f, 0.87f), new Vector2(0.9f, 0.97f));

            for (int i = 0; i < VehicleFactory.Catalog.Length; i++)
            {
                VehicleCatalogEntry entry = VehicleFactory.Catalog[i];
                int row = i / 2;
                int col = i % 2;
                float xMin = col == 0 ? 0.03f : 0.51f;
                float xMax = col == 0 ? 0.49f : 0.97f;
                float yMax = 0.84f - row * 0.21f;
                float yMin = yMax - 0.18f;

                RectTransform card = CreatePanel("GCard_" + entry.type, _garagePanel.transform, new Vector2(xMin, yMin), new Vector2(xMax, yMax), new Color(0.12f, 0.24f, 0.48f));
                Text info = CreateText("Info", card, $"{entry.name} ({Mathf.RoundToInt(entry.topSpeed * 3.6f)} km/h)", 20, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetRect(info.rectTransform, new Vector2(0.04f, 0.10f), new Vector2(0.62f, 0.90f));

                bool unlocked = GameManager.Instance != null && GameManager.Instance.IsVehicleUnlocked(entry.type);
                string label = unlocked ? "SPAWN" : $"BUY {entry.price}";
                Color btnColor = unlocked ? new Color(0.18f, 0.78f, 0.38f) : new Color(0.96f, 0.62f, 0.14f);

                CreateHudButton(card, label, btnColor, new Vector2(0.64f, 0.16f), new Vector2(0.96f, 0.84f), () =>
                {
                    if (GameManager.Instance == null) return;
                    if (!GameManager.Instance.IsVehicleUnlocked(entry.type))
                    {
                        if (!GameManager.Instance.SpendCoins(entry.price))
                        {
                            ShowToast("Not enough Coins! Complete missions to earn more.");
                            return;
                        }
                        GameManager.Instance.UnlockVehicle(entry.type);
                    }

                    GameManager.Instance.SelectVehicle(entry.type);
                    if (VehicleEnterExit.Instance != null)
                    {
                        VehicleController spawned = VehicleEnterExit.Instance.SpawnOrReplaceGarageVehicle(entry.type, GameManager.Instance.Data.selectedPaintIndex);
                        ShowToast($"{entry.name} spawned at City Garage!");
                        if (PlayerController.Instance != null && Vector3.Distance(PlayerController.Instance.transform.position, spawned.transform.position) < 25f)
                        {
                            VehicleEnterExit.Instance.EnterVehicle(spawned);
                        }
                    }
                    _garagePanel.SetActive(false);
                });
            }

            // Paint Color Swatches
            Text paintTxt = CreateText("PaintLbl", _garagePanel.transform, "Paint:", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetRect(paintTxt.rectTransform, new Vector2(0.04f, 0.06f), new Vector2(0.14f, 0.15f));
            for (int p = 0; p < 6; p++)
            {
                int paintIdx = p;
                Color swatch = CartoonMaterialLibrary.GetVehiclePaintColor(paintIdx);
                CreateHudButton(_garagePanel.transform, "", swatch, new Vector2(0.15f + p * 0.065f, 0.06f), new Vector2(0.205f + p * 0.065f, 0.15f), () =>
                {
                    if (GameManager.Instance != null) GameManager.Instance.SelectPaint(paintIdx);
                    ShowToast("Selected new vehicle paint color!");
                });
            }

            CreateHudButton(_garagePanel.transform, "CLOSE", new Color(0.86f, 0.28f, 0.28f), new Vector2(0.70f, 0.04f), new Vector2(0.96f, 0.15f), () => _garagePanel.SetActive(false));
        }

        private void BuildShopPanel()
        {
            _shopPanel = CreatePanel("ShopPanel", _safeAreaRoot, new Vector2(0.18f, 0.14f), new Vector2(0.82f, 0.86f), new Color(0.06f, 0.14f, 0.34f, 0.96f)).gameObject;
            Text h = CreateText("Header", _shopPanel.transform, "JADUI SUPER MARKET", 38, FontStyle.Bold, new Color(1f, 0.90f, 0.25f), TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.1f, 0.83f), new Vector2(0.9f, 0.95f));

            CreateShopRow(_shopPanel.transform, "Magic Speed Energy Drink (+Turbo Run)", 60, 0.62f, 0.78f, () =>
            {
                if (GameManager.Instance != null && GameManager.Instance.SpendCoins(60))
                {
                    if (PlayerController.Instance != null) PlayerController.Instance.ActivateSpeedBoost(25f);
                    ShowToast("Magic Speed Boost Activated!");
                    _shopPanel.SetActive(false);
                }
                else ShowToast("Need 60 Coins!");
            });

            CreateShopRow(_shopPanel.transform, "Instant Vehicle Repair Kit", 80, 0.42f, 0.58f, () =>
            {
                if (GameManager.Instance != null && GameManager.Instance.SpendCoins(80))
                {
                    foreach (VehicleController v in FindObjectsOfType<VehicleController>()) v.RepairFull();
                    ShowToast("All nearby vehicles repaired to 100%!");
                    _shopPanel.SetActive(false);
                }
                else ShowToast("Need 80 Coins!");
            });

            CreateShopRow(_shopPanel.transform, "Royal Mansion Golden VIP Pass", 300, 0.22f, 0.38f, () =>
            {
                if (GameManager.Instance != null && GameManager.Instance.Data.hasRoyalMansionVipPass)
                {
                    ShowToast("You already own the Royal Mansion VIP Pass!");
                    return;
                }
                if (GameManager.Instance != null && GameManager.Instance.SpendCoins(300))
                {
                    GameManager.Instance.Data.hasRoyalMansionVipPass = true;
                    GameManager.Instance.MarkItemPurchased("royal_vip_pass");
                    ShowToast("Royal Mansion VIP Pass Unlocked!");
                    _shopPanel.SetActive(false);
                }
                else ShowToast("Need 300 Coins!");
            });

            CreateHudButton(_shopPanel.transform, "CLOSE", new Color(0.86f, 0.28f, 0.28f), new Vector2(0.36f, 0.05f), new Vector2(0.64f, 0.16f), () => _shopPanel.SetActive(false));
            _shopPanel.SetActive(false);
        }

        private void CreateShopRow(Transform parent, string title, int price, float yMin, float yMax, UnityEngine.Events.UnityAction onBuy)
        {
            RectTransform row = CreatePanel("ShopRow_" + price, parent, new Vector2(0.06f, yMin), new Vector2(0.94f, yMax), new Color(0.12f, 0.24f, 0.48f));
            Text lbl = CreateText("Lbl", row, title, 24, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetRect(lbl.rectTransform, new Vector2(0.04f, 0.1f), new Vector2(0.70f, 0.9f));
            CreateHudButton(row, $"BUY {price}", new Color(0.18f, 0.78f, 0.38f), new Vector2(0.73f, 0.15f), new Vector2(0.96f, 0.85f), onBuy);
        }

        private void BuildMapPanel()
        {
            _mapPanel = CreatePanel("WorldMapPanel", _safeAreaRoot, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), new Color(0.05f, 0.12f, 0.28f, 0.96f)).gameObject;
            Text h = CreateText("Header", _mapPanel.transform, "JADUI OPEN WORLD MAP (TAP LOCATION TO TRAVEL)", 30, FontStyle.Bold, new Color(1f, 0.90f, 0.25f), TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.05f, 0.87f), new Vector2(0.95f, 0.97f));

            // Map Canvas Board
            RectTransform board = CreatePanel("MapBoard", _mapPanel.transform, new Vector2(0.04f, 0.06f), new Vector2(0.68f, 0.85f), new Color(0.24f, 0.68f, 0.34f));
            // River on map
            CreatePanel("River", board, new Vector2(0.63f, 0f), new Vector2(0.70f, 1f), new Color(0.14f, 0.68f, 0.94f));
            // Roads
            CreatePanel("RoadEW", board, new Vector2(0.05f, 0.48f), new Vector2(0.88f, 0.52f), new Color(0.24f, 0.26f, 0.30f));
            CreatePanel("RoadNS", board, new Vector2(0.48f, 0.08f), new Vector2(0.52f, 0.92f), new Color(0.24f, 0.26f, 0.30f));

            // Fast-Travel Landmark List + Map Pins
            if (MapManager.Instance != null)
            {
                List<WorldLandmark> landmarks = MapManager.Instance.Landmarks;
                for (int i = 0; i < landmarks.Count; i++)
                {
                    WorldLandmark lm = landmarks[i];
                    Vector2 norm = MapManager.Instance.WorldToNormalizedMap(lm.worldPosition);

                    RectTransform pin = CreatePanel("Pin_" + lm.id, board, norm, norm, lm.markerColor);
                    pin.sizeDelta = new Vector2(18, 18);

                    float yMax = 0.85f - i * 0.068f;
                    float yMin = yMax - 0.058f;
                    CreateHudButton(_mapPanel.transform, lm.displayName, new Color(0.14f, 0.32f, 0.62f), new Vector2(0.71f, yMin), new Vector2(0.96f, yMax), () =>
                    {
                        MapManager.Instance.TeleportPlayerToLandmark(lm.id);
                        _mapPanel.SetActive(false);
                    });
                }
            }

            _fullMapWaypointDot = CreatePanel("MapWaypoint", board, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.2f, 1f, 0.4f));
            _fullMapWaypointDot.sizeDelta = new Vector2(24, 24);
            _fullMapWaypointDot.gameObject.SetActive(false);

            _fullMapPlayerDot = CreatePanel("MapPlayer", board, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
            _fullMapPlayerDot.sizeDelta = new Vector2(22, 22);

            CreateHudButton(_mapPanel.transform, "CLOSE MAP", new Color(0.86f, 0.26f, 0.26f), new Vector2(0.71f, 0.04f), new Vector2(0.96f, 0.11f), () => _mapPanel.SetActive(false));
            _mapPanel.SetActive(false);
        }

        private void BuildMissionCompletePanel()
        {
            _missionCompletePanel = CreatePanel("MissionCompletePanel", _safeAreaRoot, new Vector2(0.26f, 0.24f), new Vector2(0.74f, 0.78f), new Color(0.08f, 0.20f, 0.44f, 0.96f)).gameObject;
            Text h = CreateText("Header", _missionCompletePanel.transform, "MISSION COMPLETE!", 44, FontStyle.Bold, new Color(1f, 0.88f, 0.18f), TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.05f, 0.72f), new Vector2(0.95f, 0.94f));

            _completeTitleText = CreateText("MTitle", _missionCompletePanel.transform, "Mission", 30, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetRect(_completeTitleText.rectTransform, new Vector2(0.05f, 0.50f), new Vector2(0.95f, 0.68f));

            _completeRewardText = CreateText("MReward", _missionCompletePanel.transform, "+200 COINS", 34, FontStyle.Bold, new Color(0.28f, 0.96f, 0.48f), TextAnchor.MiddleCenter);
            SetRect(_completeRewardText.rectTransform, new Vector2(0.05f, 0.30f), new Vector2(0.95f, 0.48f));

            CreateHudButton(_missionCompletePanel.transform, "AWESOME!", new Color(0.18f, 0.78f, 0.38f), new Vector2(0.28f, 0.08f), new Vector2(0.72f, 0.24f), () => _missionCompletePanel.SetActive(false));
            _missionCompletePanel.SetActive(false);
        }

        public void TogglePause()
        {
            if (GameManager.Instance == null) return;
            bool next = !GameManager.Instance.IsPaused;
            GameManager.Instance.SetPaused(next);
            if (_pausePanel != null) _pausePanel.SetActive(next);
            if (!next && _settingsPanel != null) _settingsPanel.SetActive(false);
        }

        public void OpenMissionsPanel()
        {
            CloseAllModals();
            RefreshMissionsPanelContents();
            if (_missionsPanel != null) _missionsPanel.SetActive(true);
        }

        public void OpenGaragePanel()
        {
            CloseAllModals();
            RefreshGaragePanelContents();
            if (_garagePanel != null) _garagePanel.SetActive(true);
        }

        public void OpenShopPanel(string shopTitle)
        {
            CloseAllModals();
            if (_shopPanel != null) _shopPanel.SetActive(true);
        }

        public void OpenMapPanel()
        {
            CloseAllModals();
            if (_mapPanel != null) _mapPanel.SetActive(true);
        }

        private void CloseAllModals()
        {
            if (_pausePanel != null) _pausePanel.SetActive(false);
            if (_settingsPanel != null) _settingsPanel.SetActive(false);
            if (_missionsPanel != null) _missionsPanel.SetActive(false);
            if (_garagePanel != null) _garagePanel.SetActive(false);
            if (_shopPanel != null) _shopPanel.SetActive(false);
            if (_mapPanel != null) _mapPanel.SetActive(false);
        }

        private RectTransform CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            SetRect(rt, anchorMin, anchorMax);
            if (color.a > 0f)
            {
                Image img = go.AddComponent<Image>();
                img.color = color;
            }
            return rt;
        }

        private Text CreateText(string name, Transform parent, string content, int size, FontStyle style, Color color, TextAnchor align)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Text txt = go.AddComponent<Text>();
            txt.font = _font;
            txt.text = content;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        private Button CreateHudButton(Transform parent, string label, Color color, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            SetRect(rt, min, max);
            Image img = go.AddComponent<Image>();
            img.color = color;
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            Text txt = CreateText("Label", go.transform, label, 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetRect(txt.rectTransform, Vector2.zero, Vector2.one);
            return btn;
        }

        private void CreateHoldButton(Transform parent, string label, Color color, Vector2 min, Vector2 max, System.Action<bool> onHoldChanged)
        {
            GameObject go = new GameObject("HoldBtn_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            SetRect(rt, min, max);
            Image img = go.AddComponent<Image>();
            img.color = color;

            EventTrigger trigger = go.AddComponent<EventTrigger>();

            EventTrigger.Entry down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ => onHoldChanged(true));
            trigger.triggers.Add(down);

            EventTrigger.Entry up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ => onHoldChanged(false));
            trigger.triggers.Add(up);

            EventTrigger.Entry exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ => onHoldChanged(false));
            trigger.triggers.Add(exit);

            Text txt = CreateText("Label", go.transform, label, 24, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetRect(txt.rectTransform, Vector2.zero, Vector2.one);
        }

        private void SetRect(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
