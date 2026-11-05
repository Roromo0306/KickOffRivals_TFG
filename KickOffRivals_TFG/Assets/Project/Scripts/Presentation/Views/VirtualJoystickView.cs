using System;
using UnityEngine;
using UnityEngine.EventSystems;
using KickOffRivals.Application.Ports;

namespace KickOffRivals.Presentation.Views
{
    public sealed class VirtualJoystickView : MonoBehaviour, IInputReader, IPointerDownHandler,IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;

        [SerializeField, Range(0.1f, 1f)] private float handleTravelPercent = 0.55f;

        private Vector2 _direction;
        private int? _activePointerId;

        public float Horizontal => _direction.x;
        public float Vertical => _direction.y;

        private void Awake()
        {
            if(background == null)
            {
                background = GetComponent<RectTransform>();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId.HasValue)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            UpdateJoystick(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
           if(_activePointerId != eventData.pointerId)
            {
                return;
            }

            UpdateJoystick(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if(_activePointerId != eventData.pointerId)
            {
                return;

            }
            ResetJoystick();
        }

        private void UpdateJoystick(PointerEventData eventData)
        {
            if(background == null || handle == null)
            {
                return;
            }

            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                return;
            }

            float radius =  Mathf.Min(background.rect.width, background.rect.height) * 0.5f;

            radius *= handleTravelPercent;

            if(radius <= 0f)
            {
                return;
            }

            Vector2 offset = localPoint - background.rect.center;

            _direction = Vector2.ClampMagnitude(offset / radius, 1f);

            handle.anchoredPosition = _direction * radius;
        }

        private void ResetJoystick()
        {
            _direction = Vector2.zero;
            _activePointerId = null;

            if(handle != null)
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