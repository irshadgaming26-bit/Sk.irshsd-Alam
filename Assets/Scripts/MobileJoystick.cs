using UnityEngine;
using UnityEngine.EventSystems;

namespace JaduiMobileLife
{
    /// <summary>
    /// Touch-friendly virtual thumbstick for left-hand landscape movement.
    /// Tracks individual pointerId so multi-touch camera drag + jump works simultaneously on Android.
    /// </summary>
    public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("UI References")]
        public RectTransform background;
        public RectTransform handle;

        [Header("Settings")]
        [SerializeField] private float handleRange = 65f;
        [SerializeField] private float deadZone = 0.08f;

        private Vector2 _inputVector = Vector2.zero;
        private int _activePointerId = -1;
        private Canvas _parentCanvas;

        public float Horizontal => _inputVector.x;
        public float Vertical => _inputVector.y;
        public Vector2 Direction => _inputVector;

        private void Awake()
        {
            if (background == null) background = GetComponent<RectTransform>();
            _parentCanvas = GetComponentInParent<Canvas>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1) return;
            _activePointerId = eventData.pointerId;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId || background == null) return;

            Camera cam = (_parentCanvas != null && _parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                ? _parentCanvas.worldCamera
                : null;

            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, cam, out localPoint))
            {
                Vector2 radius = background.sizeDelta * 0.5f;
                float maxRadius = Mathf.Max(radius.x, 40f);
                Vector2 normalized = localPoint / maxRadius;

                if (normalized.magnitude > 1f)
                    normalized = normalized.normalized;

                _inputVector = normalized.magnitude < deadZone ? Vector2.zero : normalized;

                if (handle != null)
                {
                    handle.anchoredPosition = _inputVector * handleRange;
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            ResetJoystick();
        }

        public void ResetJoystick()
        {
            _activePointerId = -1;
            _inputVector = Vector2.zero;
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }
        }

        private void OnDisable()
        {
            ResetJoystick();
        }
    }
}
