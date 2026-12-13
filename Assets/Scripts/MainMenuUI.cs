using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JaduiMobileLife
{
    /// <summary>
    /// Builds and controls the landscape Main Menu scene with a live 3D Jadui Mobile showcase,
    /// Play, Garage, Missions, and Settings panels.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        private GameObject _heroShowcase;
        private JaduiCharacterBuilder _heroAnim;

        private GameObject _settingsPanel;
        private GameObject _garagePanel;
        private GameObject _missionsInfoPanel;
        private Text _coinsText;
        private Text _qualityLabel;

        private void Awake()
        {
            if (AndroidFullscreen.Instance != null)
                AndroidFullscreen.Instance.ApplyFullscreen();
        }

        private void Start()
        {
            Setup3DShowcase();
            BuildMenuCanvas();
        }

        private void Update()
        {
            if (_heroShowcase != null)
            {
                _heroShowcase.transform.Rotate(Vector3.up, 22f * Time.deltaTime);
            }
            if (_heroAnim != null)
            {
                _heroAnim.AnimateCharacter(0f, true, false);
            }
        }

        private void Setup3DShowcase()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.24f, 0.56f);
            cam.transform.position = new Vector3(0f, 1.35f, -4.4f);
            cam.transform.rotation = Quaternion.Euler(4f, 0f, 0f);

            if (FindObjectOfType<Light>() == null)
            {
                GameObject lightGo = new GameObject("MenuSun");
                Light l = lightGo.AddComponent<Light>();
                l.type = LightType.Directional;
                l.intensity = 1.2f;
                lightGo.transform.rotation = Quaternion.Euler(35f, -30f, 0f);
            }

            // Pedestal
            GameObject pedestal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pedestal.name = "HeroPedestal";
            pedestal.transform.position = new Vector3(-1.35f, -0.15f, 0f);
            pedestal.transform.localScale = new Vector3(1.8f, 0.15f, 1.8f);
            pedestal.GetComponent<Renderer>().sharedMaterial = CartoonMaterialLibrary.GetEmissive("MenuPedestal", new Color(0.16f, 0.58f, 0.98f), new Color(0.08f, 0.35f, 0.75f));

            // Jadui Mobile Hero facing camera (+Z rotated 180 so screen smiles at camera!)
            _heroShowcase = new GameObject("JaduiMobileShowcase");
            _heroShowcase.transform.position = new Vector3(-1.35f, 0f, 0f);
            _heroShowcase.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            _heroAnim = _heroShowcase.AddComponent<JaduiCharacterBuilder>();
            _heroAnim.BuildIfNeeded();
        }

        private void BuildMenuCanvas()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject canvasGo = new GameObject("MainMenuCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Safe-Area Container
            RectTransform root = CreatePanel("SafeRoot", canvasGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.clear);

            // Top Banner & Coins
            Text title = CreateText("TitleText", root, "JADUI MOBILE LIFE", 64, FontStyle.Bold, new Color(1f, 0.92f, 0.25f), TextAnchor.UpperLeft);
            SetRect(title.rectTransform, new Vector2(0.04f, 0.80f), new Vector2(0.55f, 0.95f));

            Text subtitle = CreateText("SubtitleText", root, "3D Cartoon Open-World Adventure", 28, FontStyle.Bold, Color.white, TextAnchor.UpperLeft);
            SetRect(subtitle.rectTransform, new Vector2(0.04f, 0.73f), new Vector2(0.50f, 0.82f));

            int coins = GameManager.Instance != null ? GameManager.Instance.Data.coins : 250;
            _coinsText = CreateText("CoinsBadge", root, $"COINS: {coins}", 32, FontStyle.Bold, new Color(1f, 0.85f, 0.2f), TextAnchor.MiddleRight);
            SetRect(_coinsText.rectTransform, new Vector2(0.68f, 0.86f), new Vector2(0.96f, 0.95f));

            // Right-side Action Menu Stack
            RectTransform menuCol = CreatePanel("MenuButtons", root, new Vector2(0.58f, 0.14f), new Vector2(0.95f, 0.80f), Vector2.zero, Vector2.zero, new Color(0.04f, 0.10f, 0.26f, 0.72f));

            CreateMenuButton(menuCol, "PLAY GAME", new Color(0.16f, 0.78f, 0.36f), 0.76f, 0.94f, () =>
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
                if (GameManager.Instance != null) GameManager.Instance.LoadSceneWithScreen(GameManager.SceneOpenWorld);
            });

            CreateMenuButton(menuCol, "GARAGE & VEHICLES", new Color(0.16f, 0.56f, 0.96f), 0.54f, 0.71f, () =>
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
                ShowGarageModal(true);
            });

            CreateMenuButton(menuCol, "MISSIONS OVERVIEW", new Color(0.96f, 0.62f, 0.14f), 0.32f, 0.49f, () =>
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
                ShowMissionsModal(true);
            });

            CreateMenuButton(menuCol, "SETTINGS", new Color(0.36f, 0.44f, 0.62f), 0.10f, 0.27f, () =>
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
                ShowSettingsModal(true);
            });

            BuildSettingsModal(root);
            BuildGarageModal(root);
            BuildMissionsModal(root);
        }

        private void BuildSettingsModal(RectTransform root)
        {
            _settingsPanel = CreatePanel("SettingsModal", root, new Vector2(0.18f, 0.12f), new Vector2(0.82f, 0.88f), Vector2.zero, Vector2.zero, new Color(0.06f, 0.14f, 0.32f, 0.96f)).gameObject;

            Text h = CreateText("Header", _settingsPanel.transform, "GAME SETTINGS", 42, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.1f, 0.84f), new Vector2(0.9f, 0.96f));

            string[] qNames = { "Low (Battery)", "Medium (Balanced)", "High (Sharp)" };
            int currentQ = GameManager.Instance != null ? GameManager.Instance.Data.qualityLevel : 1;
            _qualityLabel = CreateText("QualityText", _settingsPanel.transform, $"Graphics Quality: {qNames[Mathf.Clamp(currentQ, 0, 2)]}", 30, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetRect(_qualityLabel.rectTransform, new Vector2(0.08f, 0.64f), new Vector2(0.58f, 0.78f));

            CreateButtonAt(_settingsPanel.transform, "LOW", new Color(0.3f, 0.5f, 0.7f), new Vector2(0.58f, 0.65f), new Vector2(0.70f, 0.77f), () => SetQuality(0, qNames));
            CreateButtonAt(_settingsPanel.transform, "MED", new Color(0.2f, 0.65f, 0.9f), new Vector2(0.72f, 0.65f), new Vector2(0.84f, 0.77f), () => SetQuality(1, qNames));
            CreateButtonAt(_settingsPanel.transform, "HIGH", new Color(0.18f, 0.78f, 0.42f), new Vector2(0.86f, 0.65f), new Vector2(0.96f, 0.77f), () => SetQuality(2, qNames));

            Text volLabel = CreateText("VolText", _settingsPanel.transform, "Master Volume", 28, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetRect(volLabel.rectTransform, new Vector2(0.08f, 0.46f), new Vector2(0.42f, 0.58f));
            Slider volSlider = CreateSlider(_settingsPanel.transform, new Vector2(0.46f, 0.48f), new Vector2(0.92f, 0.56f), GameManager.Instance != null ? GameManager.Instance.Data.masterVolume : 0.85f, v =>
            {
                if (GameManager.Instance != null) GameManager.Instance.SetMasterVolume(v);
            });

            Text musLabel = CreateText("MusText", _settingsPanel.transform, "Music Volume", 28, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetRect(musLabel.rectTransform, new Vector2(0.08f, 0.30f), new Vector2(0.42f, 0.42f));
            CreateSlider(_settingsPanel.transform, new Vector2(0.46f, 0.32f), new Vector2(0.92f, 0.40f), GameManager.Instance != null ? GameManager.Instance.Data.musicVolume : 0.65f, v =>
            {
                if (GameManager.Instance != null) GameManager.Instance.SetMusicVolume(v);
            });

            CreateButtonAt(_settingsPanel.transform, "RESET SAVE", new Color(0.85f, 0.25f, 0.25f), new Vector2(0.08f, 0.08f), new Vector2(0.38f, 0.20f), () =>
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.ResetProgress();
                    _coinsText.text = $"COINS: {GameManager.Instance.Data.coins}";
                }
            });

            CreateButtonAt(_settingsPanel.transform, "CLOSE", new Color(0.16f, 0.72f, 0.36f), new Vector2(0.64f, 0.08f), new Vector2(0.92f, 0.20f), () => ShowSettingsModal(false));

            _settingsPanel.SetActive(false);
        }

        private void BuildGarageModal(RectTransform root)
        {
            _garagePanel = CreatePanel("GarageModal", root, new Vector2(0.10f, 0.08f), new Vector2(0.90f, 0.92f), Vector2.zero, Vector2.zero, new Color(0.06f, 0.14f, 0.32f, 0.96f)).gameObject;

            Text h = CreateText("Header", _garagePanel.transform, "JADUI GARAGE", 40, FontStyle.Bold, new Color(1f, 0.9f, 0.25f), TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.1f, 0.86f), new Vector2(0.9f, 0.96f));

            for (int i = 0; i < VehicleFactory.Catalog.Length; i++)
            {
                VehicleCatalogEntry entry = VehicleFactory.Catalog[i];
                int row = i / 2;
                int col = i % 2;
                float xMin = col == 0 ? 0.04f : 0.51f;
                float xMax = col == 0 ? 0.49f : 0.96f;
                float yMax = 0.82f - row * 0.22f;
                float yMin = yMax - 0.19f;

                RectTransform card = CreatePanel("VehCard_" + entry.type, _garagePanel.transform, new Vector2(xMin, yMin), new Vector2(xMax, yMax), Vector2.zero, Vector2.zero, new Color(0.12f, 0.24f, 0.48f));
                Text info = CreateText("Info", card, $"{entry.name}\nSpeed: {Mathf.RoundToInt(entry.topSpeed * 3.6f)} km/h", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetRect(info.rectTransform, new Vector2(0.04f, 0.1f), new Vector2(0.60f, 0.9f));

                bool unlocked = GameManager.Instance != null && GameManager.Instance.IsVehicleUnlocked(entry.type);
                bool selected = GameManager.Instance != null && GameManager.Instance.Data.selectedVehicle == (int)entry.type;
                string btnLabel = unlocked ? (selected ? "SELECTED" : "SELECT") : $"BUY {entry.price}";
                Color btnColor = unlocked ? (selected ? new Color(0.16f, 0.78f, 0.36f) : new Color(0.2f, 0.58f, 0.96f)) : new Color(0.96f, 0.65f, 0.14f);

                CreateButtonAt(card, btnLabel, btnColor, new Vector2(0.62f, 0.18f), new Vector2(0.96f, 0.82f), () =>
                {
                    if (GameManager.Instance == null) return;
                    if (GameManager.Instance.IsVehicleUnlocked(entry.type))
                    {
                        GameManager.Instance.SelectVehicle(entry.type);
                    }
                    else if (GameManager.Instance.SpendCoins(entry.price))
                    {
                        GameManager.Instance.UnlockVehicle(entry.type);
                        GameManager.Instance.SelectVehicle(entry.type);
                        _coinsText.text = $"COINS: {GameManager.Instance.Data.coins}";
                    }
                    Destroy(_garagePanel);
                    BuildGarageModal(root);
                    _garagePanel.SetActive(true);
                });
            }

            CreateButtonAt(_garagePanel.transform, "BACK TO MENU", new Color(0.85f, 0.28f, 0.28f), new Vector2(0.36f, 0.04f), new Vector2(0.64f, 0.14f), () => ShowGarageModal(false));
            _garagePanel.SetActive(false);
        }

        private void BuildMissionsModal(RectTransform root)
        {
            _missionsInfoPanel = CreatePanel("MissionsInfoModal", root, new Vector2(0.14f, 0.10f), new Vector2(0.86f, 0.90f), Vector2.zero, Vector2.zero, new Color(0.06f, 0.14f, 0.32f, 0.96f)).gameObject;

            Text h = CreateText("Header", _missionsInfoPanel.transform, "LIFE SIMULATOR MISSIONS", 40, FontStyle.Bold, new Color(1f, 0.9f, 0.25f), TextAnchor.MiddleCenter);
            SetRect(h.rectTransform, new Vector2(0.1f, 0.84f), new Vector2(0.9f, 0.96f));

            string summary =
                "1. DRIVING: City Boulevard Drive (+200 Coins)\n" +
                "2. RACING: Cartoon Circuit Speed Cup (+400 Coins)\n" +
                "3. DELIVERY: Market-to-Village Parcel Express (+250 Coins)\n" +
                "4. EXPLORATION: Visit Hospital, Police, School & Park (+220 Coins)\n" +
                "5. COLLECTION: Golden Magic Chips Hunt (+300 Coins)\n" +
                "6. ROYAL MANSION: VIP Gate, Grand Foyer, Garden & Pool (+500 Coins)";

            Text body = CreateText("Body", _missionsInfoPanel.transform, summary, 26, FontStyle.Normal, Color.white, TextAnchor.MiddleLeft);
            SetRect(body.rectTransform, new Vector2(0.08f, 0.24f), new Vector2(0.92f, 0.82f));

            CreateButtonAt(_missionsInfoPanel.transform, "ENTER WORLD & PLAY", new Color(0.16f, 0.78f, 0.36f), new Vector2(0.12f, 0.06f), new Vector2(0.52f, 0.18f), () =>
            {
                if (GameManager.Instance != null) GameManager.Instance.LoadSceneWithScreen(GameManager.SceneOpenWorld);
            });

            CreateButtonAt(_missionsInfoPanel.transform, "CLOSE", new Color(0.35f, 0.45f, 0.65f), new Vector2(0.58f, 0.06f), new Vector2(0.88f, 0.18f), () => ShowMissionsModal(false));
            _missionsInfoPanel.SetActive(false);
        }

        private void SetQuality(int level, string[] qNames)
        {
            if (GameManager.Instance != null) GameManager.Instance.SetQualityLevel(level);
            if (_qualityLabel != null) _qualityLabel.text = $"Graphics Quality: {qNames[level]}";
        }

        private void ShowSettingsModal(bool show) { if (_settingsPanel != null) _settingsPanel.SetActive(show); }
        private void ShowGarageModal(bool show) { if (_garagePanel != null) _garagePanel.SetActive(show); }
        private void ShowMissionsModal(bool show) { if (_missionsInfoPanel != null) _missionsInfoPanel.SetActive(show); }

        private void CreateMenuButton(Transform parent, string label, Color bgColor, float yMin, float yMax, UnityEngine.Events.UnityAction onClick)
        {
            CreateButtonAt(parent, label, bgColor, new Vector2(0.08f, yMin), new Vector2(0.92f, yMax), onClick);
        }

        private RectTransform CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            if (color.a > 0f)
            {
                Image img = go.AddComponent<Image>();
                img.color = color;
            }
            return rt;
        }

        private Text CreateText(string name, Transform parent, string content, int fontSize, FontStyle style, Color color, TextAnchor align)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Text txt = go.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (txt.font == null) txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        private void CreateButtonAt(Transform parent, string label, Color color, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            SetRect(rt, anchorMin, anchorMax);
            Image img = go.AddComponent<Image>();
            img.color = color;
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            Text txt = CreateText("Label", go.transform, label, 26, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetRect(txt.rectTransform, Vector2.zero, Vector2.one);
        }

        private Slider CreateSlider(Transform parent, Vector2 anchorMin, Vector2 anchorMax, float initial, UnityEngine.Events.UnityAction<float> onChanged)
        {
            GameObject go = new GameObject("Slider");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            SetRect(rt, anchorMin, anchorMax);

            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.25f, 0.45f);

            GameObject fillArea = new GameObject("FillArea");
            fillArea.transform.SetParent(go.transform, false);
            RectTransform faRt = fillArea.AddComponent<RectTransform>();
            SetRect(faRt, Vector2.zero, Vector2.one);

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fRt = fill.AddComponent<RectTransform>();
            SetRect(fRt, Vector2.zero, Vector2.one);
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.22f, 0.78f, 0.98f);

            Slider slider = go.AddComponent<Slider>();
            slider.fillRect = fRt;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = initial;
            slider.onValueChanged.AddListener(onChanged);
            return slider;
        }

        private void SetRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
