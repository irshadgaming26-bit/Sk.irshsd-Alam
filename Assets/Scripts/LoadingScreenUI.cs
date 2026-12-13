using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace JaduiMobileLife
{
    /// <summary>
    /// Landscape fullscreen loading screen that asynchronously loads OpenWorld or MainMenu
    /// while displaying progress and helpful Jadui Mobile gameplay tips.
    /// </summary>
    public class LoadingScreenUI : MonoBehaviour
    {
        private Image _progressFill;
        private Text _percentText;

        private readonly string[] _tips =
        {
            "TIP: Visit the Royal Mansion across the eastern bridge!",
            "TIP: Drag anywhere on the right side of the screen to rotate the camera.",
            "TIP: Visit the Petrol Station for free vehicle repairs and a speed boost!",
            "TIP: Win Races at the Racing Area to afford the Royal Hypercar!"
        };

        private void Start()
        {
            if (AndroidFullscreen.Instance != null)
                AndroidFullscreen.Instance.ApplyFullscreen();

            BuildLoadingUI();
            StartCoroutine(LoadTargetSceneAsync());
        }

        private void BuildLoadingUI()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.18f, 0.44f);

            GameObject canvasGo = new GameObject("LoadingCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            Text title = CreateText("Title", canvasGo.transform, "JADUI MOBILE LIFE", 60, FontStyle.Bold, new Color(1f, 0.90f, 0.2f));
            SetRect(title.rectTransform, new Vector2(0.15f, 0.62f), new Vector2(0.85f, 0.78f));

            Text tip = CreateText("Tip", canvasGo.transform, _tips[Random.Range(0, _tips.Length)], 30, FontStyle.Bold, Color.white);
            SetRect(tip.rectTransform, new Vector2(0.10f, 0.40f), new Vector2(0.90f, 0.54f));

            GameObject barBg = new GameObject("ProgressBg");
            barBg.transform.SetParent(canvasGo.transform, false);
            RectTransform bgRt = barBg.AddComponent<RectTransform>();
            SetRect(bgRt, new Vector2(0.20f, 0.24f), new Vector2(0.80f, 0.30f));
            barBg.AddComponent<Image>().color = new Color(0.14f, 0.26f, 0.52f);

            GameObject barFill = new GameObject("ProgressFill");
            barFill.transform.SetParent(barBg.transform, false);
            RectTransform fillRt = barFill.AddComponent<RectTransform>();
            SetRect(fillRt, Vector2.zero, new Vector2(0f, 1f));
            _progressFill = barFill.AddComponent<Image>();
            _progressFill.color = new Color(0.18f, 0.85f, 0.45f);

            _percentText = CreateText("Percent", canvasGo.transform, "Loading... 0%", 28, FontStyle.Bold, Color.white);
            SetRect(_percentText.rectTransform, new Vector2(0.30f, 0.14f), new Vector2(0.70f, 0.22f));
        }

        private IEnumerator LoadTargetSceneAsync()
        {
            string target = GameManager.PendingTargetScene;
            if (string.IsNullOrEmpty(target)) target = GameManager.SceneOpenWorld;

            yield return new WaitForSeconds(0.25f);

            AsyncOperation op = SceneManager.LoadSceneAsync(target);
            op.allowSceneActivation = false;

            float visualProgress = 0f;
            while (!op.isDone)
            {
                float targetProgress = Mathf.Clamp01(op.progress / 0.9f);
                visualProgress = Mathf.MoveTowards(visualProgress, targetProgress, Time.deltaTime * 1.4f);

                if (_progressFill != null) _progressFill.rectTransform.anchorMax = new Vector2(visualProgress, 1f);
                if (_percentText != null) _percentText.text = $"Loading World... {Mathf.RoundToInt(visualProgress * 100f)}%";

                if (visualProgress >= 0.99f && op.progress >= 0.9f)
                {
                    if (_progressFill != null) _progressFill.rectTransform.anchorMax = Vector2.one;
                    op.allowSceneActivation = true;
                }
                yield return null;
            }
        }

        private Text CreateText(string name, Transform parent, string content, int size, FontStyle style, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = content;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            return t;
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
