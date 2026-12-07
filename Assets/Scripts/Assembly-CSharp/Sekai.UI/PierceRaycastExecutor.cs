using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.UI
{
	public class PierceRaycastExecutor
	{
		private readonly global::UnityEngine.GameObject executor;

		private global::UnityEngine.GameObject[] ignores;

		public PierceRaycastExecutor(global::UnityEngine.GameObject executor)
		{
			this.executor = executor;
		}

		public void SetIgnores(global::UnityEngine.GameObject[] ignores)
		{
			this.ignores = ignores;
		}

		public global::UnityEngine.GameObject Execute<T>(global::UnityEngine.EventSystems.PointerEventData pointerData, global::UnityEngine.EventSystems.ExecuteEvents.EventFunction<T> functor) where T : global::UnityEngine.EventSystems.IEventSystemHandler
		{
			if (global::UnityEngine.EventSystems.EventSystem.current == null)
			{
				return null;
			}
			global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> list = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
			global::UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerData, list);
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.EventSystems.RaycastResult> source = list.Where((global::UnityEngine.EventSystems.RaycastResult x) =>
			{
				PierceRaycastExecutor pierceRaycastExecutor = this;
				return pierceRaycastExecutor.RaycastResultPredicate<T>(x, pierceRaycastExecutor.executor, pointerData);
			});
			if (!source.Any())
			{
				return null;
			}
			global::UnityEngine.EventSystems.RaycastResult raycastResult = source.First();
			bool flag = global::UnityEngine.EventSystems.ExecuteEvents.Execute(target: raycastResult.gameObject, eventData: pointerData, functor: functor);
			return raycastResult.gameObject;
		}

		private bool RaycastResultPredicate<T>(global::UnityEngine.EventSystems.RaycastResult raycastResult, global::UnityEngine.GameObject executor, global::UnityEngine.EventSystems.PointerEventData pointerData) where T : global::UnityEngine.EventSystems.IEventSystemHandler
		{
			if (!(((global::UnityEngine.EventSystems.RaycastResult)raycastResult).gameObject == null))
			{
				if (((global::UnityEngine.EventSystems.RaycastResult)raycastResult).gameObject == executor)
				{
					return false;
				}
				if (!ignores.IsNullOrEmpty() && ignores.Any((global::UnityEngine.GameObject x) => x == ((global::UnityEngine.EventSystems.RaycastResult)raycastResult).gameObject))
				{
					return false;
				}
				if (!global::UnityEngine.EventSystems.ExecuteEvents.CanHandleEvent<T>(((global::UnityEngine.EventSystems.RaycastResult)raycastResult).gameObject))
				{
					return false;
				}
				return !(raycastResult.module.GetType() != pointerData.pointerCurrentRaycast.module.GetType());
			}
			return false;
		}
	}
}
