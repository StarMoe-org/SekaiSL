using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Sekai
{
	public class EventSystemGestureListener : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class GestureEvent : global::UnityEngine.Events.UnityEvent<global::Sekai.PointerGestureData>
		{
		}

		public struct DragInfo
		{
			public global::UnityEngine.Vector2 StartPosition;

			public float StartTime;

			public DragInfo(global::UnityEngine.Vector3 pos, float time)
			{
				this = default;
				this.StartPosition.x = pos.x;
				this.StartPosition.y = pos.y;
				this.StartTime = time;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.EventSystemGestureHandler> gestureHandlers;

		[global::UnityEngine.SerializeField]
		private GestureEvent onPinchScale;

		[global::UnityEngine.SerializeField]
		private GestureEvent onDrag;

		[global::UnityEngine.SerializeField]
		private GestureEvent onDragEnd;

		[global::UnityEngine.SerializeField]
		private GestureEvent onFlick;

		[global::UnityEngine.SerializeField]
		private float singleDragThreshold = 10f;

		[global::UnityEngine.SerializeField]
		private float flickThresholdTime = 1f;

		private global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> pointerList = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData>(2);

		private PointerGestureData gestureData;

		private float screenDistance;

		private bool isDragging;

		private bool isPrevFrameDragging;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.EventSystemGestureListener.DragInfo> dragInfo = new global::System.Collections.Generic.Dictionary<int, global::Sekai.EventSystemGestureListener.DragInfo>();

		private global::System.Action _onPinchScaleEnd;

		public int TouchCount => pointerList.Count;

		public GestureEvent OnPinchScale => onPinchScale;

		public GestureEvent OnSingleDrag => onDrag;

		public GestureEvent OnDragEndEvent => onDragEnd;

		public GestureEvent OnFlick => onFlick;

		public float FlickThresholdTime
		{
			get
			{
				return flickThresholdTime;
			}
			set
			{
				flickThresholdTime = value;
			}
		}

		private void Awake()
		{
			gestureData = new PointerGestureData();
			int width = global::UnityEngine.Screen.width;
			int width2 = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			int height2 = global::UnityEngine.Screen.height;
			global::System.Collections.Generic.List<global::Sekai.EventSystemGestureHandler> list = gestureHandlers;
			screenDistance = (float)global::System.Math.Sqrt((float)(width2 * width + height2 * height));
			foreach (EventSystemGestureHandler item in list)
			{
				RegisterCallBack(item);
			}
		}

		public void AddGestureHandler(EventSystemGestureHandler handler)
		{
			if (gestureHandlers.Find((EventSystemGestureHandler x) => x.Equals(handler)) == null)
			{
				gestureHandlers.Add(handler);
				RegisterCallBack(handler);
			}
		}

		public void RemoveGestureHandler(EventSystemGestureHandler handler)
		{
			if (gestureHandlers.Find((EventSystemGestureHandler x) => x.Equals(handler)) != null)
			{
				bool flag = gestureHandlers.Remove(handler);
				RemoveCallBack(handler);
			}
		}

		public void CleanUpGestureHandler()
		{
			while (true)
			{
				int num = gestureHandlers.FindIndex((EventSystemGestureHandler x) => x == null);
				if (num == -1)
				{
					break;
				}
				gestureHandlers.RemoveAt(num);
			}
		}

		public void ClearGestureHandler()
		{
			foreach (EventSystemGestureHandler gestureHandler in gestureHandlers)
			{
				if (!(gestureHandler == null))
				{
					RemoveCallBack(gestureHandler);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.EventSystemGestureHandler> list = gestureHandlers;
			int count = list.Count;
			list.Clear();
		}

		public void SetOnPinchScaleEnd(global::System.Action onPinchScaleEnd)
		{
			_onPinchScaleEnd = onPinchScaleEnd;
		}

		private void RegisterCallBack(EventSystemGestureHandler handler)
		{
			handler.OnPointerUpEvent.AddListener(OnPointerUp);
			handler.OnPointerDownEvent.AddListener(OnPointerDown);
			handler.OnBeginDragEvent.AddListener(OnBeginDrag);
			handler.OnDragEvent.AddListener(OnDrag);
			handler.OnEndDragEvent.AddListener(OnEndDrag);
		}

		private void RemoveCallBack(EventSystemGestureHandler handler)
		{
			handler.OnPointerUpEvent.RemoveListener(OnPointerUp);
			handler.OnPointerDownEvent.RemoveListener(OnPointerDown);
			handler.OnBeginDragEvent.RemoveListener(OnBeginDrag);
			handler.OnDragEvent.RemoveListener(OnDrag);
			handler.OnEndDragEvent.RemoveListener(OnEndDrag);
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			UpdatePointerInfo(eventData);
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::UnityEngine.EventSystems.PointerEventData pointerEventData = pointerList.Find((global::UnityEngine.EventSystems.PointerEventData e) => eventData.pointerId == e.pointerId);
			if (pointerEventData != null)
			{
				bool flag = pointerList.Remove(pointerEventData);
			}
			if (pointerList.Count <= 1)
			{
				_onPinchScaleEnd?.Invoke();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::UnityEngine.Vector2 position = eventData.position;
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			bool flag = dragInfo.ContainsKey(eventData.pointerId);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.EventSystemGestureListener.DragInfo> dictionary = dragInfo;
			int pointerId = eventData.pointerId;
			if (flag)
			{
				dictionary[pointerId] = new DragInfo
				{
					StartPosition = position,
					StartTime = realtimeSinceStartup
				};
			}
			else
			{
				dictionary.Add(pointerId, new DragInfo
				{
					StartPosition = position,
					StartTime = realtimeSinceStartup
				});
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			UpdatePointerInfo(eventData);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!this.dragInfo.ContainsKey(eventData.pointerId))
			{
				return;
			}
			DragInfo dragInfo = this.dragInfo[eventData.pointerId];
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float num = flickThresholdTime;
			if (realtimeSinceStartup - dragInfo.StartTime <= num)
			{
				PointerGestureData pointerGestureData = gestureData;
				if (pointerGestureData == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector2 position = eventData.position;
				pointerGestureData.FlickVector = new global::UnityEngine.Vector2
				{
					x = position.x - dragInfo.StartPosition.x,
					y = position.y - dragInfo.StartPosition.y
				};
				GestureEvent gestureEvent = onFlick;
				if (gestureEvent == null)
				{
					this.dragInfo.Remove(eventData.pointerId);
					return;
				}
				gestureEvent.Invoke(gestureData);
			}
			this.dragInfo.Remove(eventData.pointerId);
		}

		private void UpdatePointerInfo(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> list = pointerList;
			if (list.Count <= 1 && list.Find((global::UnityEngine.EventSystems.PointerEventData e) => eventData.pointerId == e.pointerId) == null)
			{
				pointerList.Add(eventData);
			}
		}

		private void UpdateDragGestureData()
		{
			PointerGestureData pointerGestureData = gestureData;
			long num = 0L;
			int num2 = 0;
			while (num < pointerGestureData.PointerCount)
			{
				global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> list = pointerList;
				pointerGestureData.ScreenPosition[(nint)num] = list[num2].position;
				PointerGestureData pointerGestureData2 = gestureData;
				global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> list2 = pointerList;
				pointerGestureData2.DragDelta[(nint)num] = list2[num2].delta;
				pointerGestureData = gestureData;
				num++;
				num2++;
			}
		}

		private void Update()
		{
			PointerGestureData pointerGestureData = gestureData;
			float distance = pointerGestureData.Distance;
			int pointerCount = pointerGestureData.PointerCount;
			pointerGestureData.PrevDistance = distance;
			pointerGestureData.PrevPointerCount = pointerCount;
			int count = pointerList.Count;
			pointerGestureData.PointerCount = ((count >= 2) ? 2 : count);
			PointerGestureData pointerGestureData2 = gestureData;
			long num = 0L;
			int num2 = 0;
			while (num < pointerGestureData2.PointerCount)
			{
				global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> list = pointerList;
				pointerGestureData2.ScreenPosition[(nint)num] = list[num2].position;
				PointerGestureData pointerGestureData3 = gestureData;
				global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> list2 = pointerList;
				pointerGestureData3.DragDelta[(nint)num] = list2[num2].delta;
				pointerGestureData2 = gestureData;
				num++;
				num2++;
			}
			global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> list3 = pointerList;
			int count2 = list3.Count;
			if (count2 >= 1)
			{
				if (count2 == 1)
				{
					pointerGestureData2.DeltaScale = 0f;
					pointerGestureData2.Distance = 0f;
					if (onDrag != null)
					{
						global::UnityEngine.EventSystems.PointerEventData pointerEventData = list3[0];
						float x = pointerEventData.pressPosition.x;
						float y = pointerEventData.pressPosition.y;
						global::UnityEngine.EventSystems.PointerEventData pointerEventData2 = pointerList[0];
						float x2 = pointerEventData2.position.x;
						float y2 = pointerEventData2.position.y;
						float num3 = singleDragThreshold;
						if (global::System.Math.Abs((float)global::System.Math.Sqrt(x * x + y * y) - (float)global::System.Math.Sqrt(x2 * x2 + y2 * y2)) > num3)
						{
							global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> list4 = pointerList;
							gestureData.PointerEventData = list4[0];
							onDrag.Invoke(gestureData);
							isDragging = true;
						}
					}
				}
				else
				{
					global::UnityEngine.EventSystems.PointerEventData pointerEventData3 = list3[0];
					global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData> list5 = pointerList;
					float x3 = pointerEventData3.position.x;
					float y3 = pointerEventData3.position.y;
					global::UnityEngine.EventSystems.PointerEventData pointerEventData4 = list5[1];
					PointerGestureData pointerGestureData4 = gestureData;
					float x4 = pointerEventData4.position.x;
					float y4 = pointerEventData4.position.y;
					int prevPointerCount = pointerGestureData4.PrevPointerCount;
					pointerGestureData4.Distance = (float)global::System.Math.Sqrt((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4));
					float num4;
					if (prevPointerCount >= 2)
					{
						num4 = pointerGestureData4.PrevDistance;
					}
					else
					{
						pointerGestureData4.PrevDistance = (float)global::System.Math.Sqrt((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4));
						num4 = (float)global::System.Math.Sqrt((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4));
					}
					pointerGestureData4.DeltaScale = (float)global::System.Math.Sqrt((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)) - num4;
					float num5 = screenDistance;
					pointerGestureData4.NormalizeDeltaScale = ((float)global::System.Math.Sqrt((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)) - num4) / num5;
					onPinchScale?.Invoke(pointerGestureData4);
				}
			}
			else
			{
				isDragging = false;
			}
			if (isPrevFrameDragging)
			{
				if (isDragging)
				{
					isPrevFrameDragging = isDragging;
					return;
				}
				GestureEvent gestureEvent = onDragEnd;
				if (gestureEvent == null)
				{
					isPrevFrameDragging = isDragging;
					return;
				}
				gestureEvent.Invoke(gestureData);
			}
			isPrevFrameDragging = isDragging;
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				Initialize();
			}
		}

		public void Initialize()
		{
			pointerList = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.PointerEventData>(2);
			gestureData = new PointerGestureData();
			isDragging = false;
			isPrevFrameDragging = false;
			dragInfo = new global::System.Collections.Generic.Dictionary<int, global::Sekai.EventSystemGestureListener.DragInfo>();
		}
	}
}
