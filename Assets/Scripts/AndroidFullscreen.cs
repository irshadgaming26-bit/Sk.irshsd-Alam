using UnityEngine;
using UnityEngine.SceneManagement;

namespace JaduiMobileLife
{
    /// <summary>
    /// Enforces Landscape-only orientation and true Android Immersive Sticky Fullscreen
    /// (hiding status bar, navigation bar, and extending into notch/cutout areas),
    /// similar to competitive mobile games like Free Fire.
    /// Persists across scene loads and restores fullscreen after pause/focus changes.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class AndroidFullscreen : MonoBehaviour
    {
        private static AndroidFullscreen _instance;
        public static AndroidFullscreen Instance => _instance;

        [Header("Orientation Settings")]
        [SerializeField] private bool allowLandscapeRight = true;

        private const int SYSTEM_UI_FLAG_LAYOUT_STABLE = 0x00000100;
        private const int SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION = 0x00000200;
        private const int SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN = 0x00000400;
        private const int SYSTEM_UI_FLAG_HIDE_NAVIGATION = 0x00000002;
        private const int SYSTEM_UI_FLAG_FULLSCREEN = 0x00000004;
        private const int SYSTEM_UI_FLAG_IMMERSIVE_STICKY = 0x00001000;

        private const int FLAG_FULLSCREEN = 0x00000400;
        private const int FLAG_KEEP_SCREEN_ON = 0x00000080;
        private const int LAYOUT_IN_DISPLAY_CUTOUT_MODE_SHORT_EDGES = 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInitialize()
        {
            ApplyLandscapeOrientation();

            if (_instance == null)
            {
                GameObject go = new GameObject("AndroidFullscreenManager");
                _instance = go.AddComponent<AndroidFullscreen>();
                DontDestroyOnLoad(go);
            }
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            ApplyLandscapeOrientation();
            ApplyFullscreen();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Start()
        {
            ApplyLandscapeOrientation();
            ApplyFullscreen();
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyLandscapeOrientation();
            ApplyFullscreen();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
            {
                ApplyLandscapeOrientation();
                ApplyFullscreen();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
            {
                ApplyLandscapeOrientation();
                ApplyFullscreen();
            }
        }

        public static void ApplyLandscapeOrientation()
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;

            if (Screen.orientation == ScreenOrientation.Portrait ||
                Screen.orientation == ScreenOrientation.PortraitUpsideDown)
            {
                Screen.orientation = ScreenOrientation.LandscapeLeft;
            }
            else
            {
                Screen.orientation = ScreenOrientation.AutoRotation;
            }

            Screen.fullScreen = true;
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        public void ApplyFullscreen()
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = allowLandscapeRight;
            Screen.orientation = allowLandscapeRight
                ? ScreenOrientation.AutoRotation
                : ScreenOrientation.LandscapeLeft;
            Screen.fullScreen = true;

#if UNITY_ANDROID && !UNITY_EDITOR
            ApplyAndroidImmersiveMode();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private void ApplyAndroidImmersiveMode()
        {
            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (activity == null) return;

                    activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                    {
                        try
                        {
                            AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow");
                            if (window == null) return;

                            window.Call("addFlags", FLAG_FULLSCREEN | FLAG_KEEP_SCREEN_ON);

                            int sdkInt = GetAndroidSdkInt();

                            // Allow rendering into display cutouts/notches (Android 9+ / API 28+)
                            if (sdkInt >= 28)
                            {
                                AndroidJavaObject layoutParams = window.Call<AndroidJavaObject>("getAttributes");
                                if (layoutParams != null)
                                {
                                    layoutParams.Set("layoutInDisplayCutoutMode", LAYOUT_IN_DISPLAY_CUTOUT_MODE_SHORT_EDGES);
                                    window.Call("setAttributes", layoutParams);
                                }
                            }

                            // Android 11+ (API 30+) WindowInsetsController
                            if (sdkInt >= 30)
                            {
                                window.Call("setDecorFitsSystemWindows", false);
                                AndroidJavaObject insetsController = window.Call<AndroidJavaObject>("getInsetsController");
                                if (insetsController != null)
                                {
                                    using (AndroidJavaClass insetsType = new AndroidJavaClass("android.view.WindowInsets$Type"))
                                    {
                                        int statusBars = insetsType.CallStatic<int>("statusBars");
                                        int navBars = insetsType.CallStatic<int>("navigationBars");
                                        insetsController.Call("hide", statusBars | navBars);
                                    }

                                    // BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE = 2
                                    insetsController.Call("setSystemBarsBehavior", 2);
                                }
                            }

                            // Legacy & fallback systemUiVisibility flags for Android 7-10 and OEM skins
                            AndroidJavaObject decorView = window.Call<AndroidJavaObject>("getDecorView");
                            if (decorView != null)
                            {
                                int flags =
                                    SYSTEM_UI_FLAG_LAYOUT_STABLE |
                                    SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION |
                                    SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN |
                                    SYSTEM_UI_FLAG_HIDE_NAVIGATION |
                                    SYSTEM_UI_FLAG_FULLSCREEN |
                                    SYSTEM_UI_FLAG_IMMERSIVE_STICKY;

                                decorView.Call("setSystemUiVisibility", flags);
                            }
                        }
                        catch (System.Exception innerEx)
                        {
                            Debug.LogWarning("[AndroidFullscreen] UI Thread error: " + innerEx.Message);
                        }
                    }));
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[AndroidFullscreen] Failed to apply Android immersive mode: " + ex.Message);
            }
        }

        private int GetAndroidSdkInt()
        {
            using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                return version.GetStatic<int>("SDK_INT");
            }
        }
#endif
    }
}
