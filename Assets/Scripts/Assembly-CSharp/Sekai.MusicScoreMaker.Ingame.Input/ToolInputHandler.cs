using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Input
{
	public class ToolInputHandler : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IDragHandler
	{
		public delegate void OnLongPressEvent(global::UnityEngine.EventSystems.PointerEventData eventData);

		public delegate void OnClickEvent(global::UnityEngine.EventSystems.PointerEventData eventData);

		public delegate void OnDragEvent(global::UnityEngine.EventSystems.PointerEventData eventData);

		public delegate void OnPointerDownEvent(global::UnityEngine.EventSystems.PointerEventData eventData);

		public delegate void OnPointerUpEvent(global::UnityEngine.EventSystems.PointerEventData eventData, bool isLongPress, bool isDragging);

		public delegate void OnPinchEvent(float pinchDelta);

		private bool _isPointerDown;

		private bool _isLongPress;

		private bool _isDragging;

		private bool _isPinching;

		private bool _wasPinching;

		private float _pointerDownTimer;

		private float _requiredHoldTime = 0.3f;

		private global::UnityEngine.EventSystems.PointerEventData _pointerDownEventData;

		private global::UnityEngine.RectTransform _rectTransform;

		private float _previousPinchDistance;

		private int _touchCount;

		private int _activePointerId = int.MinValue;

		private event OnLongPressEvent _onLongPressEvent;

		private event OnClickEvent _onClickEvent;

		private event OnDragEvent _onDragEvent;

		private event OnPointerDownEvent _onPointerDownEvent;

		private event OnPointerUpEvent _onPointerUpEvent;

		private event OnPinchEvent _onPinchEvent;

		public void RemoveAllAndAddListener(OnClickEvent onClickEvent = null, OnLongPressEvent onLongPressEvent = null, OnDragEvent onDragEvent = null, OnPointerDownEvent onPointerDownEvent = null, OnPointerUpEvent onPointerUpEvent = null, OnPinchEvent onPinchEvent = null)
		{
			RemoveAllListeners();
			AddListener(onClickEvent, onLongPressEvent, onDragEvent, onPointerDownEvent, onPointerUpEvent, onPinchEvent);
		}

		public void AddListener(OnClickEvent onClickEvent = null, OnLongPressEvent onLongPressEvent = null, OnDragEvent onDragEvent = null, OnPointerDownEvent onPointerDownEvent = null, OnPointerUpEvent onPointerUpEvent = null, OnPinchEvent onPinchEvent = null)
		{
			if (onClickEvent != null)
			{
				_onClickEvent += onClickEvent;
			}
			if (onLongPressEvent != null)
			{
				_onLongPressEvent += onLongPressEvent;
			}
			if (onDragEvent != null)
			{
				_onDragEvent += onDragEvent;
			}
			if (onPointerDownEvent != null)
			{
				_onPointerDownEvent += onPointerDownEvent;
			}
			if (onPointerUpEvent != null)
			{
				_onPointerUpEvent += onPointerUpEvent;
			}
			if (onPinchEvent != null)
			{
				_onPinchEvent += onPinchEvent;
			}
		}

		public void RemoveAllListeners()
		{
			this._onClickEvent = null;
			this._onLongPressEvent = null;
			this._onDragEvent = null;
			this._onPointerDownEvent = null;
			this._onPointerUpEvent = null;
			this._onPinchEvent = null;
		}

		private void OnDisable()
		{
			_pointerDownEventData = null;
			_pointerDownTimer = 0f;
			_previousPinchDistance = 0f;
			_isPointerDown = false;
			_isLongPress = false;
			_isDragging = false;
			_isPinching = false;
			_touchCount = 0;
			_activePointerId = int.MinValue;
			_wasPinching = false;
		}

		private void Update()
		{
			OnLongPress();
			DetectPinch();
		}

		private void OnLongPress()
		{
			if (this._onLongPressEvent != null && _isPointerDown && !_isLongPress && !_isDragging)
			{
				float pointerDownTimer = _pointerDownTimer;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float requiredHoldTime = _requiredHoldTime;
				_pointerDownTimer = pointerDownTimer + deltaTime;
				if (!(pointerDownTimer + deltaTime < requiredHoldTime))
				{
					OnLongPressEvent onLongPressEvent = this._onLongPressEvent;
					_isLongPress = true;
					onLongPressEvent?.Invoke(_pointerDownEventData);
				}
			}
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!_isPointerDown)
			{
				this._onPointerDownEvent?.Invoke(eventData);
				SetPointerEventData(eventData);
			}
		}

		private void SetPointerEventData(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_pointerDownEventData = eventData;
			int touchCount = _touchCount;
			int pointerId = eventData.pointerId;
			_isPointerDown = true;
			_isLongPress = false;
			_isDragging = false;
			_wasPinching = false;
			_pointerDownTimer = 0f;
			_touchCount = touchCount + 1;
			_activePointerId = pointerId;
		}

		private void ResetPointerEventData()
		{
			_pointerDownEventData = null;
			_pointerDownTimer = 0f;
			_previousPinchDistance = 0f;
			_isPointerDown = false;
			_isLongPress = false;
			_isDragging = false;
			_isPinching = false;
			_touchCount = 0;
			_activePointerId = int.MinValue;
			_wasPinching = false;
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			int num = _touchCount + -1;
			num &= ~((int)((uint)num >> 31 << 31) >> 31);
			int activePointerId = _activePointerId;
			int pointerId = eventData.pointerId;
			_touchCount = num;
			if (num <= 1)
			{
				_isPinching = false;
				_previousPinchDistance = 0f;
			}
			if (pointerId == activePointerId)
			{
				this._onPointerUpEvent?.Invoke(eventData, _isLongPress, _isDragging);
				_isPointerDown = false;
			}
		}

		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			int pointerId = eventData.pointerId;
			int activePointerId = _activePointerId;
			if (pointerId != activePointerId)
			{
				return;
			}
			bool isDragging = _isDragging;
			if (!isDragging)
			{
				bool isLongPress = _isLongPress;
				int num;
				if (isLongPress)
				{
					num = ((pointerId == activePointerId) ? 1 : 0) & 1;
				}
				else if (_wasPinching)
				{
					num = ((!isDragging) ? (((pointerId == activePointerId) ? 1 : 0) & 1) : 0);
				}
				else
				{
					this._onClickEvent?.Invoke(eventData);
					num = ((!isLongPress) ? ((!isDragging) ? (((pointerId == activePointerId) ? 1 : 0) & 1) : 0) : 0);
				}
				if (num != 0)
				{
					_wasPinching = false;
					_isPointerDown = false;
				}
			}
			else
			{
				_wasPinching = false;
				_isPointerDown = false;
			}
		}

		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!_isPinching && _isPointerDown)
			{
				if (_wasPinching)
				{
					_wasPinching = false;
				}
				else if (!_isLongPress)
				{
					OnDragEvent onDragEvent = this._onDragEvent;
					_isDragging = true;
					onDragEvent?.Invoke(eventData);
				}
			}
		}

		private void DetectPinch()
		{
			if (UnityEngine.Input.touchSupported && UnityEngine.Input.touchCount > 1 && UnityEngine.Input.touchCount == 2)
			{
				global::UnityEngine.Touch touch = UnityEngine.Input.GetTouch(0);
				global::UnityEngine.Touch touch2 = UnityEngine.Input.GetTouch(1);
				global::UnityEngine.Vector2 position = touch.position;
				global::UnityEngine.Vector2 position2 = touch2.position;
				if (_isPinching)
				{
					float previousPinchDistance = _previousPinchDistance;
					if (global::System.Math.Abs((float)global::System.Math.Sqrt((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) - previousPinchDistance) > 1f)
					{
						OnPinchEvent onPinchEvent = this._onPinchEvent;
						if (onPinchEvent != null)
						{
							onPinchEvent((float)global::System.Math.Sqrt((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) - previousPinchDistance);
							_previousPinchDistance = (float)global::System.Math.Sqrt((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
						}
						else
						{
							_previousPinchDistance = (float)global::System.Math.Sqrt((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
						}
					}
				}
				else
				{
					_isPinching = true;
					_wasPinching = true;
					_previousPinchDistance = (float)global::System.Math.Sqrt((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
				}
			}
			else if (_isPinching)
			{
				_isPinching = false;
				_previousPinchDistance = 0f;
			}
		}

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}
	}
}
