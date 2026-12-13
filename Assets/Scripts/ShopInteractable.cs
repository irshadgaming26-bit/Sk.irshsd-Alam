using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Interactive world stations: Market Shop, Petrol & Repair Station, and City Garage Terminal.
    /// </summary>
    public class ShopInteractable : MonoBehaviour, IInteractable
    {
        public string shopName = "Jadui Super Market";
        public bool isGarageTerminal = false;
        public bool isPetrolStation = false;

        public string GetInteractPrompt()
        {
            if (isGarageTerminal) return "Open Garage";
            if (isPetrolStation) return "Refuel & Repair";
            return "Open Shop";
        }

        public void Interact(PlayerController player)
        {
            if (isGarageTerminal)
            {
                if (UIManager.Instance != null) UIManager.Instance.OpenGaragePanel();
                return;
            }

            if (isPetrolStation)
            {
                VehicleController[] allVehicles = FindObjectsOfType<VehicleController>();
                int repaired = 0;
                foreach (VehicleController v in allVehicles)
                {
                    if (Vector3.Distance(v.transform.position, transform.position) < 16f)
                    {
                        v.RepairFull();
                        repaired++;
                    }
                }
                player.ActivateSpeedBoost(20f);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin();
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowToast(repaired > 0
                        ? "Vehicle Refueled & Repaired + Speed Boost!"
                        : "Jadui Turbo Energy Recharged!");
                }
                return;
            }

            if (UIManager.Instance != null)
            {
                UIManager.Instance.OpenShopPanel(shopName);
            }
        }
    }
}
