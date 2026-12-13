using System;
using System.Collections.Generic;
using UnityEngine;

namespace JaduiMobileLife
{
    public enum MissionCategory
    {
        Driving,
        Racing,
        Delivery,
        Exploration,
        Collection,
        Mansion
    }

    [Serializable]
    public class MissionDefinition
    {
        public string missionId;
        public string title;
        public MissionCategory category;
        public string description;
        public int rewardCoins;
        public float timeLimitSeconds; // 0 = no time limit
        public bool requireVehicle;
        public List<Vector3> waypoints = new List<Vector3>();
        public List<string> stepLabels = new List<string>();
    }

    /// <summary>
    /// Manages all 6 mission categories (Driving, Racing, Delivery, Exploration,
    /// Collection, and Royal Mansion), active 3D beacons, timers, and coin rewards.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        public List<MissionDefinition> Missions { get; private set; } = new List<MissionDefinition>();
        public MissionDefinition ActiveMission { get; private set; }
        public int CurrentStepIndex { get; private set; }
        public float RemainingTime { get; private set; }

        private GameObject _activeBeacon;
        private List<GameObject> _collectionTargets = new List<GameObject>();
        private int _collectedCount;

        public event Action OnMissionStateChanged;

        private void Awake()
        {
            Instance = this;
            InitializeMissions();
        }

        private void InitializeMissions()
        {
            Missions.Clear();

            // 1. Driving Mission
            Missions.Add(new MissionDefinition
            {
                missionId = "mission_driving_tour",
                title = "City Boulevard Drive",
                category = MissionCategory.Driving,
                description = "Hop into any car and drive through the 4 City Boulevard checkpoints.",
                rewardCoins = 200,
                timeLimitSeconds = 0f,
                requireVehicle = true,
                waypoints = new List<Vector3>
                {
                    new Vector3(0f, 0.5f, 0f),
                    new Vector3(-40f, 0.5f, 0f),
                    new Vector3(-62f, 0.5f, 45f),
                    new Vector3(0f, 0.5f, 72f)
                },
                stepLabels = new List<string>
                {
                    "Drive to City Center Crossroad",
                    "Cruise West along Main Boulevard",
                    "Turn North onto West Ring Road",
                    "Finish at North School Boulevard"
                }
            });

            // 2. Racing Mission
            Missions.Add(new MissionDefinition
            {
                missionId = "mission_racing_cup",
                title = "Cartoon Circuit Race",
                category = MissionCategory.Racing,
                description = "Race a full lap around the Racing Area before time runs out!",
                rewardCoins = 400,
                timeLimitSeconds = 65f,
                requireVehicle = true,
                waypoints = new List<Vector3>
                {
                    new Vector3(-110f, 0.5f, 70f),
                    new Vector3(-144f, 0.5f, 102f),
                    new Vector3(-110f, 0.5f, 134f),
                    new Vector3(-76f, 0.5f, 102f),
                    new Vector3(-110f, 0.5f, 70f)
                },
                stepLabels = new List<string>
                {
                    "Enter Start Grid at Racing Area",
                    "Hit West Turn Checkpoint",
                    "Blast through North Straight",
                    "Clear East Corner",
                    "Cross the Checkered Finish Line!"
                }
            });

            // 3. Delivery Mission
            Missions.Add(new MissionDefinition
            {
                missionId = "mission_delivery_express",
                title = "Village Parcel Delivery",
                category = MissionCategory.Delivery,
                description = "Pick up a magic parcel at Jadui Super Market and deliver it to the Village Well.",
                rewardCoins = 250,
                timeLimitSeconds = 90f,
                requireVehicle = false,
                waypoints = new List<Vector3>
                {
                    new Vector3(-20f, 0.5f, 11.5f),
                    new Vector3(-62f, 0.5f, -70f),
                    new Vector3(-104f, 0.5f, -70f)
                },
                stepLabels = new List<string>
                {
                    "Pick up parcel at Jadui Super Market",
                    "Head down South Village Road",
                    "Deliver parcel to the Village Well"
                }
            });

            // 4. Exploration Mission
            Missions.Add(new MissionDefinition
            {
                missionId = "mission_explore_town",
                title = "Town Landmarks Explorer",
                category = MissionCategory.Exploration,
                description = "Visit the Hospital, Police Station, School, and Central Park Playground.",
                rewardCoins = 220,
                timeLimitSeconds = 0f,
                requireVehicle = false,
                waypoints = new List<Vector3>
                {
                    new Vector3(-22f, 0.5f, -14f),
                    new Vector3(22f, 0.5f, 12f),
                    new Vector3(24f, 0.5f, 44f),
                    new Vector3(0f, 0.5f, 36f)
                },
                stepLabels = new List<string>
                {
                    "Visit City Hospital",
                    "Check in at Police Station",
                    "Visit Jadui Public School",
                    "Relax at Central Park Fountain"
                }
            });

            // 5. Collection Mission
            Missions.Add(new MissionDefinition
            {
                missionId = "mission_collect_chips",
                title = "Golden Magic Chips",
                category = MissionCategory.Collection,
                description = "Collect all 4 glowing Magic Chips scattered across the city & bridges.",
                rewardCoins = 300,
                timeLimitSeconds = 0f,
                requireVehicle = false,
                waypoints = new List<Vector3>
                {
                    new Vector3(22f, 1.0f, -18f),
                    new Vector3(58f, 1.2f, 0f),
                    new Vector3(58f, 1.2f, -70f),
                    new Vector3(-28f, 1.0f, -4f)
                },
                stepLabels = new List<string>
                {
                    "Collect 4 Magic Chips (Petrol, Bridges & Garage)"
                }
            });

            // 6. Royal Mansion Mission
            Missions.Add(new MissionDefinition
            {
                missionId = "mission_royal_mansion",
                title = "Royal Mansion VIP Tour",
                category = MissionCategory.Mansion,
                description = "Cross the Royal Bridge, enter the Mansion Grand Foyer, and inspect the Pool & Garden.",
                rewardCoins = 500,
                timeLimitSeconds = 0f,
                requireVehicle = false,
                waypoints = new List<Vector3>
                {
                    new Vector3(77f, 0.5f, 0f),
                    new Vector3(120f, 0.8f, 0f),
                    new Vector3(115f, 0.5f, 31f),
                    new Vector3(141f, 0.5f, 24f)
                },
                stepLabels = new List<string>
                {
                    "Arrive at Royal Mansion Golden Gate",
                    "Enter the Royal Mansion Grand Foyer",
                    "Inspect the Royal Garden Gazebo",
                    "Check the Royal Swimming Pool Deck"
                }
            });
        }

        private void Update()
        {
            if (ActiveMission == null) return;
            if (GameManager.Instance != null && GameManager.Instance.IsPaused) return;

            if (ActiveMission.timeLimitSeconds > 0f)
            {
                RemainingTime -= Time.deltaTime;
                if (RemainingTime <= 0f)
                {
                    FailActiveMission("Time ran out!");
                }
            }
        }

        public void StartMission(string missionId)
        {
            MissionDefinition def = Missions.Find(m => m.missionId == missionId);
            if (def == null) return;

            ClearActiveTriggers();

            ActiveMission = def;
            CurrentStepIndex = 0;
            _collectedCount = 0;
            RemainingTime = def.timeLimitSeconds;

            if (def.category == MissionCategory.Collection)
            {
                SpawnCollectionTargets();
            }
            else
            {
                SpawnStepBeacon();
            }

            if (MapManager.Instance != null && def.waypoints.Count > 0)
            {
                MapManager.Instance.SetWaypoint(def.waypoints[0], def.title);
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            OnMissionStateChanged?.Invoke();
        }

        public void CancelActiveMission()
        {
            ClearActiveTriggers();
            ActiveMission = null;
            if (MapManager.Instance != null) MapManager.Instance.ClearWaypoint();
            OnMissionStateChanged?.Invoke();
        }

        private void SpawnStepBeacon()
        {
            if (ActiveMission == null || CurrentStepIndex >= ActiveMission.waypoints.Count) return;

            Vector3 pos = ActiveMission.waypoints[CurrentStepIndex];
            _activeBeacon = CreateBeaconObject("MissionCheckpoint_" + CurrentStepIndex, pos, new Color(0.15f, 0.92f, 0.45f));
            MissionTrigger trigger = _activeBeacon.AddComponent<MissionTrigger>();
            trigger.InitializeStep(this, ActiveMission.requireVehicle);

            if (MapManager.Instance != null)
            {
                MapManager.Instance.SetWaypoint(pos, GetCurrentObjectiveText());
            }
        }

        private void SpawnCollectionTargets()
        {
            for (int i = 0; i < ActiveMission.waypoints.Count; i++)
            {
                Vector3 pos = ActiveMission.waypoints[i];
                GameObject chip = CreateBeaconObject("MissionChip_" + i, pos, new Color(1f, 0.80f, 0.12f));
                chip.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                MissionTrigger trigger = chip.AddComponent<MissionTrigger>();
                trigger.InitializeCollection(this);
                _collectionTargets.Add(chip);
            }
        }

        public void OnStepTriggerReached(MissionTrigger trigger)
        {
            if (ActiveMission == null) return;

            if (ActiveMission.category == MissionCategory.Collection)
            {
                _collectedCount++;
                _collectionTargets.Remove(trigger.gameObject);
                Destroy(trigger.gameObject);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin();

                if (_collectedCount >= ActiveMission.waypoints.Count)
                {
                    CompleteActiveMission();
                }
                else
                {
                    OnMissionStateChanged?.Invoke();
                }
                return;
            }

            // Sequential waypoint mission
            if (_activeBeacon != null) Destroy(_activeBeacon);
            CurrentStepIndex++;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin();

            if (CurrentStepIndex >= ActiveMission.waypoints.Count)
            {
                CompleteActiveMission();
            }
            else
            {
                SpawnStepBeacon();
                OnMissionStateChanged?.Invoke();
            }
        }

        private void CompleteActiveMission()
        {
            MissionDefinition finished = ActiveMission;
            ClearActiveTriggers();
            ActiveMission = null;

            if (MapManager.Instance != null) MapManager.Instance.ClearWaypoint();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoins(finished.rewardCoins);
                GameManager.Instance.MarkMissionCompleted(finished.missionId);
            }

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMissionComplete();

            if (UIManager.Instance != null)
                UIManager.Instance.ShowMissionComplete(finished);

            OnMissionStateChanged?.Invoke();
        }

        private void FailActiveMission(string reason)
        {
            MissionDefinition failed = ActiveMission;
            ClearActiveTriggers();
            ActiveMission = null;

            if (MapManager.Instance != null) MapManager.Instance.ClearWaypoint();

            if (UIManager.Instance != null)
                UIManager.Instance.ShowToast($"Mission Failed ({failed.title}): {reason}");

            OnMissionStateChanged?.Invoke();
        }

        public string GetCurrentObjectiveText()
        {
            if (ActiveMission == null) return "Free Roam: Explore Jadui World!";

            if (ActiveMission.category == MissionCategory.Collection)
            {
                return $"{ActiveMission.title}: {_collectedCount}/{ActiveMission.waypoints.Count} Chips";
            }

            string label = CurrentStepIndex < ActiveMission.stepLabels.Count
                ? ActiveMission.stepLabels[CurrentStepIndex]
                : ActiveMission.title;

            return $"{label} ({CurrentStepIndex + 1}/{ActiveMission.waypoints.Count})";
        }

        public Vector3? GetCurrentTargetPosition()
        {
            if (ActiveMission == null) return null;

            if (ActiveMission.category == MissionCategory.Collection)
            {
                if (_collectionTargets.Count > 0 && _collectionTargets[0] != null)
                    return _collectionTargets[0].transform.position;
                return null;
            }

            if (CurrentStepIndex < ActiveMission.waypoints.Count)
                return ActiveMission.waypoints[CurrentStepIndex];
            return null;
        }

        private void ClearActiveTriggers()
        {
            if (_activeBeacon != null)
            {
                Destroy(_activeBeacon);
                _activeBeacon = null;
            }

            foreach (GameObject go in _collectionTargets)
            {
                if (go != null) Destroy(go);
            }
            _collectionTargets.Clear();
        }

        private GameObject CreateBeaconObject(string objName, Vector3 pos, Color color)
        {
            GameObject root = new GameObject(objName);
            root.transform.position = pos;
            root.tag = "MissionCheckpoint";

            SphereCollider col = root.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 3.2f;

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.transform.SetParent(root.transform, false);
            ring.transform.localScale = new Vector3(4.2f, 0.15f, 4.2f);
            Destroy(ring.GetComponent<Collider>());
            ring.GetComponent<Renderer>().sharedMaterial = CartoonMaterialLibrary.GetEmissive("MissionRing_" + color.GetHashCode(), color, color * 1.1f);

            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.transform.SetParent(root.transform, false);
            pillar.transform.localPosition = new Vector3(0f, 5f, 0f);
            pillar.transform.localScale = new Vector3(0.55f, 5f, 0.55f);
            Destroy(pillar.GetComponent<Collider>());
            pillar.GetComponent<Renderer>().sharedMaterial = CartoonMaterialLibrary.GetTransparent("MissionBeam_" + color.GetHashCode(), new Color(color.r, color.g, color.b, 0.38f));

            return root;
        }
    }
}
