
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KickOffRivals.Presentation.Views
{
    [RequireComponent(typeof(Button))]
    public class DirectionalAimButtonView : MonoBehaviour,
        IPointerDownHandler,
        IDragHandler,
        IPointerUpHandler,
        IInitializePotentialDragHandler
    {
        [Header("Visual")]
        [SerializeField] private RectTransform handle;

        [Header("Configuracion")]
        [SerializeField, Min(0f)]
        private float dragDeadZone = 24f;

        [SerializeField, Range(0.1f, 1f)]
        private float handleTravelPercent = 0.85f;

        public event Action Tapped;
        public event Action<float, float> Aimed;

        private RectTransform _baseRect;
        private Button _button;

        private bool _isPressed;
        private int _activePointerId;

        private Vector2 _startLocal;
        private Vector2 _lastLocal;

        protected virtual void Awake()
        {
            _baseRect = GetComponent<RectTransform>();
            _button = GetComponent<Button>();

            ResetHandle();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_isPressed ||
                eventData.button !=
                PointerEventData.InputButton.Left ||
                !_button.IsInteractable())
            {
                return;
            }

            if (!TryGetLocalPoint(
                eventData, out Vector2 point))
                return;

            _isPressed = true;
            _activePointerId = eventData.pointerId;

            _startLocal = point;
            _lastLocal = point;

            ResetHandle();
        }

        public void OnInitializePotentialDrag(
            PointerEventData eventData)
        {
            if (_isPressed &&
                eventData.pointerId == _activePointerId)
            {
                eventData.useDragThreshold = false;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!IsActivePointer(eventData))
                return;

            if (!TryGetLocalPoint(
                eventData, out Vector2 point))
                return;

            _lastLocal = point;

            UpdateHandle(point - _startLocal);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!IsActivePointer(eventData))
                return;

            Vector2 delta = _lastLocal - _startLocal;

            if (TryGetLocalPoint(
                eventData, out Vector2 point))
            {
                delta = point - _startLocal;
            }

            bool isAimed =
                delta.sqrMagnitude >=
                dragDeadZone * dragDeadZone;

            _isPressed = false;
            ResetHandle();

            if (isAimed)
            {
                Vector2 direction = delta.normalized;

                Aimed?.Invoke(
                    direction.x,
                    direction.y);
            }
            else
            {
                Tapped?.Invoke();
            }
        }

        private bool IsActivePointer(
            PointerEventData eventData)
        {
            return _isPressed &&
                   eventData.pointerId == _activePointerId;
        }

        private bool TryGetLocalPoint(
            PointerEventData eventData,
            out Vector2 point)
        {
            return RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
                    _baseRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out point);
        }

        private void UpdateHandle(Vector2 delta)
        {
            if (handle == null)
                return;

            float freeWidth =
                _baseRect.rect.width - handle.rect.width;

            float freeHeight =
                _baseRect.rect.height - handle.rect.height;

            float maxTravel = Mathf.Max(
                0f,
                Mathf.Min(freeWidth, freeHeight) *
                0.5f * handleTravelPercent);

            handle.anchoredPosition =
                Vector2.ClampMagnitude(
                    delta, maxTravel);
        }

        private void ResetHandle()
        {
            if (handle != null)
                handle.anchoredPosition = Vector2.zero;
        }

        protected virtual void OnDisable()
        {
            _isPressed = false;
            ResetHandle();
        }
    }
}
