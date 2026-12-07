using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.UI
{
	public class PierceDragRaycast : PierceRaycastBase, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IInitializePotentialDragHandler
	{
		public global::System.Action OnBeginDragAction;

		public global::System.Action OnEndDragAction;

		private global::UnityEngine.GameObject target;

		public void OnInitializePotentialDrag(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			global::UnityEngine.EventSystems.ExecuteEvents.EventFunction<global::UnityEngine.EventSystems.IInitializePotentialDragHandler> functor = (global::UnityEngine.EventSystems.IInitializePotentialDragHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler == null)
				{
					throw new global::System.NullReferenceException();
				}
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
				handler.OnInitializePotentialDrag(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
			};
			target = Executor.Execute(pointerData, functor);
		}

		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			OnBeginDragAction?.Invoke();
			global::UnityEngine.EventSystems.ExecuteEvents.Execute(target: target, eventData: pointerData, functor: (global::UnityEngine.EventSystems.IBeginDragHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler == null)
				{
					throw new global::System.NullReferenceException();
				}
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
				handler.OnBeginDrag(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
			});
		}

		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			global::UnityEngine.EventSystems.ExecuteEvents.Execute(target: target, eventData: pointerData, functor: (global::UnityEngine.EventSystems.IDragHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler == null)
				{
					throw new global::System.NullReferenceException();
				}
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
				handler.OnDrag(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
			});
		}

		public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData pointerData)
		{
			bool flag = global::UnityEngine.EventSystems.ExecuteEvents.Execute(target: target, eventData: pointerData, functor: (global::UnityEngine.EventSystems.IEndDragHandler handler, global::UnityEngine.EventSystems.BaseEventData baseEventData) =>
			{
				if (handler == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (baseEventData != null)
				{
					bool flag2 = baseEventData is global::UnityEngine.EventSystems.PointerEventData;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.EventSystems.PointerEventData pointerEventData = baseEventData as global::UnityEngine.EventSystems.PointerEventData;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
				}
				handler.OnEndDrag(baseEventData as global::UnityEngine.EventSystems.PointerEventData);
			});
			OnEndDragAction?.Invoke();
		}
	}
}
