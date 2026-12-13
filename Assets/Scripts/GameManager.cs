using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JaduiMobileLife
{
    /// <summary>
    /// Central persistent game manager controlling coins, inventory, vehicles,
    /// graphics quality, scene flow, and save/load state.
    /// </summary>
    [DefaultExecutionOrder(-900)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const string SceneMainMenu = "MainMenu";
        public const string SceneLoading = "Loading";
        public const string SceneOpenWorld = "OpenWorld";

        public static string PendingTargetScene { get; private set; } = SceneOpenWorld;

        public GameSaveData Data { get; private set; }
        public bool IsPaused { get; private set; }

        public event Action<int> OnCoinsChanged;
        public event Action OnInventoryChanged;
        public event Action<bool> OnPauseStateChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureInstance()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("GameManager");
                Instance = go.AddComponent<GameManager>();
                DontDestroyOnLoad(go);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Data = SaveSystem.Load();
            ApplySettings();
        }

        public void ApplySettings()
        {
            if (Data == null) return;
            QualitySettings.SetQualityLevel(Mathf.Clamp(Data.qualityLevel, 0, QualitySettings.names.Length - 1), true);
            AudioListener.volume = Mathf.Clamp01(Data.masterVolume);
            Application.targetFrameRate = Data.qualityLevel == 0 ? 30 : 60;
        }

        public void SetQualityLevel(int level)
        {
            Data.qualityLevel = Mathf.Clamp(level, 0, 2);
            ApplySettings();
            SaveGame();
        }

        public void SetMasterVolume(float volume)
        {
            Data.masterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = Data.masterVolume;
            SaveGame();
        }

        public void SetMusicVolume(float volume)
        {
            Data.musicVolume = Mathf.Clamp01(volume);
            if (AudioManager.Instance != null)
                AudioManager.Instance.SetMusicVolume(Data.musicVolume);
            SaveGame();
        }

        public void SetCameraSensitivity(float sensitivity)
        {
            Data.cameraSensitivity = Mathf.Clamp(sensitivity, 0.3f, 2.5f);
            SaveGame();
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Data.coins += amount;
            OnCoinsChanged?.Invoke(Data.coins);
            SaveGame();
        }

        public bool SpendCoins(int amount)
        {
            if (amount < 0 || Data.coins < amount) return false;
            Data.coins -= amount;
            OnCoinsChanged?.Invoke(Data.coins);
            SaveGame();
            return true;
        }

        public bool IsVehicleUnlocked(VehicleType type)
        {
            return Data.unlockedVehicles.Contains((int)type);
        }

        public void UnlockVehicle(VehicleType type)
        {
            int id = (int)type;
            if (!Data.unlockedVehicles.Contains(id))
            {
                Data.unlockedVehicles.Add(id);
                OnInventoryChanged?.Invoke();
                SaveGame();
            }
        }

        public void SelectVehicle(VehicleType type)
        {
            if (!IsVehicleUnlocked(type)) return;
            Data.selectedVehicle = (int)type;
            OnInventoryChanged?.Invoke();
            SaveGame();
        }

        public void SelectPaint(int index)
        {
            Data.selectedPaintIndex = Mathf.Clamp(index, 0, 5);
            OnInventoryChanged?.Invoke();
            SaveGame();
        }

        public bool IsItemPurchased(string itemId)
        {
            return Data.purchasedItemIds.Contains(itemId);
        }

        public void MarkItemPurchased(string itemId)
        {
            if (!Data.purchasedItemIds.Contains(itemId))
            {
                Data.purchasedItemIds.Add(itemId);
                OnInventoryChanged?.Invoke();
                SaveGame();
            }
        }

        public bool IsMissionCompleted(string missionId)
        {
            return Data.completedMissionIds.Contains(missionId);
        }

        public void MarkMissionCompleted(string missionId)
        {
            if (!Data.completedMissionIds.Contains(missionId))
            {
                Data.completedMissionIds.Add(missionId);
                Data.totalMissionsCompleted = Data.completedMissionIds.Count;
                SaveGame();
            }
        }

        public bool IsCollectibleCollected(string collectibleId)
        {
            return Data.collectedWorldIds.Contains(collectibleId);
        }

        public void MarkCollectibleCollected(string collectibleId)
        {
            if (!Data.collectedWorldIds.Contains(collectibleId))
            {
                Data.collectedWorldIds.Add(collectibleId);
                SaveGame();
            }
        }

        public void SavePlayerTransform(Transform playerTransform)
        {
            if (playerTransform == null) return;
            Data.hasSavedPosition = true;
            Data.playerPosX = playerTransform.position.x;
            Data.playerPosY = playerTransform.position.y;
            Data.playerPosZ = playerTransform.position.z;
            Data.playerRotY = playerTransform.eulerAngles.y;
            SaveGame();
        }

        public void SaveGame()
        {
            SaveSystem.Save(Data);
        }

        public void ResetProgress()
        {
            SaveSystem.DeleteSave();
            Data = SaveSystem.Load();
            ApplySettings();
            OnCoinsChanged?.Invoke(Data.coins);
            OnInventoryChanged?.Invoke();
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            OnPauseStateChanged?.Invoke(paused);
            if (!paused && AndroidFullscreen.Instance != null)
            {
                AndroidFullscreen.Instance.ApplyFullscreen();
            }
        }

        public void LoadSceneWithScreen(string targetSceneName)
        {
            SetPaused(false);
            PendingTargetScene = targetSceneName;
            SceneManager.LoadScene(SceneLoading);
        }

        public void LoadOpenWorldDirect()
        {
            SetPaused(false);
            SceneManager.LoadScene(SceneOpenWorld);
        }

        public void ReturnToMainMenu()
        {
            SetPaused(false);
            LoadSceneWithScreen(SceneMainMenu);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveGame();
            }
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }
    }
}
