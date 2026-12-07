using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.UI
{
	public class PiercePointerRaycast : PierceRaycastBase, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IPointerEnterHandler, global::UnityEngine.EventSystems.IPointerExitHandler, global::UnityEngine.EventSystems.IPointerClickHandler
	{
		public global::System.Action OnPointerClickAction;

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			global::UnityEngine.EventSystems.ExecuteEvents.EventFunction<global::UnityEngine.EventSystems.IPointerDownHandler> functor = (global::UnityEngine.EventSystems.IPointerDownHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler != null)
				{
					if (baseEventData != null)
					{
						bool flag = baseEventData is global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::UnityEngine.EventSystems.PointerEventData pointerEventData = baseEventData as global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					handler.OnPointerDown(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
				}
			};
			Executor.Execute(pointerData, functor);
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			global::UnityEngine.EventSystems.ExecuteEvents.EventFunction<global::UnityEngine.EventSystems.IPointerUpHandler> functor = (global::UnityEngine.EventSystems.IPointerUpHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler != null)
				{
					if (baseEventData != null)
					{
						bool flag = baseEventData is global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::UnityEngine.EventSystems.PointerEventData pointerEventData = baseEventData as global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					handler.OnPointerUp(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
				}
			};
			Executor.Execute(pointerData, functor);
		}

		public void OnPointerEnter(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			global::UnityEngine.EventSystems.ExecuteEvents.EventFunction<global::UnityEngine.EventSystems.IPointerEnterHandler> functor = (global::UnityEngine.EventSystems.IPointerEnterHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler != null)
				{
					if (baseEventData != null)
					{
						bool flag = baseEventData is global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::UnityEngine.EventSystems.PointerEventData pointerEventData = baseEventData as global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					handler.OnPointerEnter(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
				}
			};
			Executor.Execute(pointerData, functor);
		}

		public void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			global::UnityEngine.EventSystems.ExecuteEvents.EventFunction<global::UnityEngine.EventSystems.IPointerExitHandler> functor = (global::UnityEngine.EventSystems.IPointerExitHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler != null)
				{
					if (baseEventData != null)
					{
						bool flag = baseEventData is global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::UnityEngine.EventSystems.PointerEventData pointerEventData = baseEventData as global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					handler.OnPointerExit(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
				}
			};
			Executor.Execute(pointerData, functor);
		}

		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			global::UnityEngine.EventSystems.ExecuteEvents.EventFunction<global::UnityEngine.EventSystems.IPointerClickHandler> functor = (global::UnityEngine.EventSystems.IPointerClickHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler != null)
				{
					if (baseEventData != null)
					{
						bool flag = baseEventData is global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::UnityEngine.EventSystems.PointerEventData pointerEventData = baseEventData as global::UnityEngine.EventSystems.PointerEventData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					handler.OnPointerClick(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
				}
			};
			global::UnityEngine.GameObject gameObject = Executor.Execute(pointerData, functor);
			OnPointerClickAction?.Invoke();
		}
	}
}
