using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace JaduiMobileLife
{
    public enum VehicleType
    {
        CityCar = 0,
        SportsCar = 1,
        SUV = 2,
        Motorcycle = 3,
        Scooter = 4,
        Truck = 5
    }

    [Serializable]
    public class GameSaveData
    {
        public int coins = 250;
        public int selectedVehicle = (int)VehicleType.CityCar;
        public List<int> unlockedVehicles = new List<int> { (int)VehicleType.CityCar, (int)VehicleType.Scooter };
        public int selectedPaintIndex = 0;
        public List<string> completedMissionIds = new List<string>();
        public List<string> purchasedItemIds = new List<string>();
        public List<string> collectedWorldIds = new List<string>();

        public int qualityLevel = 1; // 0 = Low, 1 = Medium, 2 = High
        public float masterVolume = 0.85f;
        public float musicVolume = 0.65f;
        public float cameraSensitivity = 1.0f;

        public bool hasSavedPosition = false;
        public float playerPosX = 0f;
        public float playerPosY = 1.2f;
        public float playerPosZ = -12f;
        public float playerRotY = 0f;

        public bool hasRoyalMansionVipPass = false;
        public int totalMissionsCompleted = 0;
        public int speedBoostCharges = 1;
        public int repairKitCharges = 1;
    }

    /// <summary>
    /// Handles JSON persistence to Application.persistentDataPath for Android and Desktop.
    /// </summary>
    public static class SaveSystem
    {
        private const string SaveFileName = "jadui_mobile_life_save.json";

        private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static void Save(GameSaveData data)
        {
            if (data == null) return;
            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError("[SaveSystem] Failed to save game: " + ex.Message);
            }
        }

        public static GameSaveData Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    string json = File.ReadAllText(SavePath);
                    GameSaveData loaded = JsonUtility.FromJson<GameSaveData>(json);
                    if (loaded != null)
                    {
                        EnsureDefaults(loaded);
                        return loaded;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[SaveSystem] Could not read save file, creating fresh save: " + ex.Message);
            }

            GameSaveData fresh = new GameSaveData();
            EnsureDefaults(fresh);
            Save(fresh);
            return fresh;
        }

        public static void DeleteSave()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[SaveSystem] Failed to delete save: " + ex.Message);
            }
        }

        private static void EnsureDefaults(GameSaveData data)
        {
            if (data.unlockedVehicles == null)
                data.unlockedVehicles = new List<int>();
            if (!data.unlockedVehicles.Contains((int)VehicleType.CityCar))
                data.unlockedVehicles.Add((int)VehicleType.CityCar);
            if (!data.unlockedVehicles.Contains((int)VehicleType.Scooter))
                data.unlockedVehicles.Add((int)VehicleType.Scooter);

            if (data.completedMissionIds == null)
                data.completedMissionIds = new List<string>();
            if (data.purchasedItemIds == null)
                data.purchasedItemIds = new List<string>();
            if (data.collectedWorldIds == null)
                data.collectedWorldIds = new List<string>();
        }
    }
}
