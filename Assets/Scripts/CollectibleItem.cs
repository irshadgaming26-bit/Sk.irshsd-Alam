using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Collectible world coins that spin, award currency, and persist via SaveSystem.
    /// </summary>
    public class CollectibleItem : MonoBehaviour
    {
        public string collectibleId;
        public int coinReward = 50;

        private bool _collected;

        private void Update()
        {
            transform.Rotate(Vector3.forward, 110f * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;

            bool isPlayer = other.CompareTag("Player") || other.GetComponentInParent<PlayerController>() != null;
            VehicleController veh = other.GetComponentInParent<VehicleController>();
            if (!isPlayer && (veh == null || !veh.IsOccupied)) return;

            _collected = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoins(coinReward);
                if (!string.IsNullOrEmpty(collectibleId))
                    GameManager.Instance.MarkCollectibleCollected(collectibleId);
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin();
            if (UIManager.Instance != null) UIManager.Instance.ShowToast($"+{coinReward} Magic Coins!");

            Destroy(gameObject);
        }
    }
}
