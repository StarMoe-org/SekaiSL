using System;
using Beebyte.Obfuscator;
using CP;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Sekai
{
	public class EventSystemGestureHandler : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IPointerClickHandler
	{
		[global::System.SerializableAttribute]
		public class GestureEvent : global::UnityEngine.Events.UnityEvent<global::UnityEngine.EventSystems.PointerEventData>
		{
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Events.UnityEvent onClick = new global::UnityEngine.Events.UnityEvent();

		[global::UnityEngine.SerializeField]
		private GestureEvent onClickDetail = new GestureEvent();

		[global::UnityEngine.SerializeField]
		private GestureEvent onPointerDown = new GestureEvent();

		[global::UnityEngine.SerializeField]
		private GestureEvent onPointerUp = new GestureEvent();

		[global::UnityEngine.SerializeField]
		private GestureEvent onBeginDrag = new GestureEvent();

		[global::UnityEngine.SerializeField]
		private GestureEvent onDrag = new GestureEvent();

		[global::UnityEngine.SerializeField]
		private GestureEvent onEndDrag = new GestureEvent();

		[global::UnityEngine.SerializeField]
		private bool enableDoubleClick;

		private float pressTime;

		private bool isDragging;

		public float PressTime => pressTime;

		public global::UnityEngine.Events.UnityEvent OnClickEvent => onClick;

		public GestureEvent OnClickDetailEvent => onClickDetail;

		public GestureEvent OnPointerDownEvent => onPointerDown;

		public GestureEvent OnPointerUpEvent => onPointerUp;

		public GestureEvent OnBeginDragEvent => onBeginDrag;

		public GestureEvent OnDragEvent => onDrag;

		public GestureEvent OnEndDragEvent => onEndDrag;

		private void Awake()
		{
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			if (!eventData.dragging && realtimeSinceStartup - pressTime <= 0.45f && (enableDoubleClick || (eventData.clickCount <= 1 && !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CheckAndResetIntervalTime(InputManager.IntervalUseType.Use))))
			{
				onClick?.Invoke();
				onClickDetail?.Invoke(eventData);
			}
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			GestureEvent gestureEvent = onPointerDown;
			pressTime = realtimeSinceStartup;
			gestureEvent.Invoke(eventData);
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			onPointerUp.Invoke(eventData);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			onBeginDrag.Invoke(eventData);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			onDrag.Invoke(eventData);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			onEndDrag.Invoke(eventData);
		}

		private void OnDestroy()
		{
			onClick = null;
			onClickDetail = null;
			onPointerDown = null;
			onPointerUp = null;
			onBeginDrag = null;
			onDrag = null;
			onEndDrag = null;
		}
	}
}
