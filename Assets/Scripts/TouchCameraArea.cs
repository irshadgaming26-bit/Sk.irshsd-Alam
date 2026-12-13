using UnityEngine;
using UnityEngine.EventSystems;

namespace JaduiMobileLife
{
    /// <summary>
    /// Right-side touch area for rotating the third-person and vehicle cameras.
    /// Tracks pointerId independently from the left joystick.
    /// </summary>
    public class TouchCameraArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public Vector2 LookDelta { get; private set; }

        private int _activePointerId = -1;
        private Vector2 _lastPos;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1) return;
            _activePointerId = eventData.pointerId;
            _lastPos = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            Vector2 delta = eventData.position - _lastPos;
            _lastPos = eventData.position;
            LookDelta += delta;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            _activePointerId = -1;
            LookDelta = Vector2.zero;
        }

        public Vector2 ConsumeLookDelta()
        {
            Vector2 delta = LookDelta;
            LookDelta = Vector2.zero;
            return delta;
        }

        private void OnDisable()
        {
            _activePointerId = -1;
            LookDelta = Vector2.zero;
        }
    }
}
