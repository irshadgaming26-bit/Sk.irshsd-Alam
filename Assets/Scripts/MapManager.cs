using System;
using System.Collections.Generic;
using UnityEngine;

namespace JaduiMobileLife
{
    [Serializable]
    public struct WorldLandmark
    {
        public string id;
        public string displayName;
        public Vector3 worldPosition;
        public Color markerColor;
    }

    /// <summary>
    /// Tracks world landmarks, active GPS waypoints, and supports map fast-travel / navigation.
    /// </summary>
    public class MapManager : MonoBehaviour
    {
        public static MapManager Instance { get; private set; }

        public const float WorldMinX = -175f;
        public const float WorldMaxX = 175f;
        public const float WorldMinZ = -175f;
        public const float WorldMaxZ = 175f;

        public readonly List<WorldLandmark> Landmarks = new List<WorldLandmark>();

        public bool HasWaypoint { get; private set; }
        public Vector3 WaypointPosition { get; private set; }
        public string WaypointLabel { get; private set; }

        private void Awake()
        {
            Instance = this;
            PopulateLandmarks();
        }

        private void PopulateLandmarks()
        {
            Landmarks.Clear();
            Landmarks.Add(new WorldLandmark { id = "city_center", displayName = "City Center", worldPosition = new Vector3(0f, 1.2f, -10f), markerColor = new Color(0.2f, 0.7f, 1f) });
            Landmarks.Add(new WorldLandmark { id = "garage", displayName = "City Garage", worldPosition = new Vector3(-24f, 1.2f, -10f), markerColor = new Color(0.2f, 0.9f, 0.95f) });
            Landmarks.Add(new WorldLandmark { id = "market", displayName = "Super Market", worldPosition = new Vector3(-20f, 1.2f, 11.5f), markerColor = new Color(1f, 0.78f, 0.15f) });
            Landmarks.Add(new WorldLandmark { id = "petrol", displayName = "Petrol Station", worldPosition = new Vector3(22f, 1.2f, -18f), markerColor = new Color(0.95f, 0.3f, 0.25f) });
            Landmarks.Add(new WorldLandmark { id = "hospital", displayName = "Hospital", worldPosition = new Vector3(-22f, 1.2f, -14f), markerColor = Color.white });
            Landmarks.Add(new WorldLandmark { id = "police", displayName = "Police Station", worldPosition = new Vector3(22f, 1.2f, 12f), markerColor = new Color(0.15f, 0.45f, 0.95f) });
            Landmarks.Add(new WorldLandmark { id = "school", displayName = "School", worldPosition = new Vector3(24f, 1.2f, 44f), markerColor = new Color(0.98f, 0.85f, 0.3f) });
            Landmarks.Add(new WorldLandmark { id = "park", displayName = "Central Park", worldPosition = new Vector3(0f, 1.2f, 36f), markerColor = new Color(0.22f, 0.82f, 0.36f) });
            Landmarks.Add(new WorldLandmark { id = "village", displayName = "Small Village", worldPosition = new Vector3(-104f, 1.2f, -70f), markerColor = new Color(0.92f, 0.56f, 0.24f) });
            Landmarks.Add(new WorldLandmark { id = "racing", displayName = "Racing Area", worldPosition = new Vector3(-110f, 1.2f, 70f), markerColor = new Color(0.95f, 0.22f, 0.45f) });
            Landmarks.Add(new WorldLandmark { id = "mansion", displayName = "Royal Mansion", worldPosition = new Vector3(92f, 1.2f, 0f), markerColor = new Color(1f, 0.84f, 0.16f) });
        }

        public Vector2 WorldToNormalizedMap(Vector3 worldPos)
        {
            float nx = Mathf.InverseLerp(WorldMinX, WorldMaxX, worldPos.x);
            float nz = Mathf.InverseLerp(WorldMinZ, WorldMaxZ, worldPos.z);
            return new Vector2(nx, nz);
        }

        public void SetWaypoint(Vector3 worldPos, string label)
        {
            HasWaypoint = true;
            WaypointPosition = worldPos;
            WaypointLabel = label;
        }

        public void ClearWaypoint()
        {
            HasWaypoint = false;
            WaypointLabel = string.Empty;
        }

        public void TeleportPlayerToLandmark(string landmarkId)
        {
            WorldLandmark? found = null;
            foreach (WorldLandmark lm in Landmarks)
            {
                if (lm.id == landmarkId) { found = lm; break; }
            }

            if (!found.HasValue) return;

            if (VehicleEnterExit.Instance != null && VehicleEnterExit.Instance.ActiveVehicle != null)
            {
                VehicleEnterExit.Instance.ExitVehicle();
            }

            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.TeleportTo(found.Value.worldPosition, 0f);
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowToast("Arrived at " + found.Value.displayName);
                }
            }
        }
    }
}
