using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class TouchController : global::UnityEngine.MonoBehaviour
	{
		public global::System.Action<global::UnityEngine.Vector2> OnTouch;

		public global::System.Action<bool> OnHit;

		private global::UnityEngine.GameObject hitTarget;

		private bool _isCheckChild;

		private void Update()
		{
			CheckTouch();
		}

		private void CheckTouch()
		{
			global::UnityEngine.Touch[] touches = global::Sekai.NativeInput.Touches;
			if (touches.Length >= 1)
			{
				global::UnityEngine.Touch touch = touches[0];
				if (touch.phase == global::UnityEngine.TouchPhase.Began)
				{
					OnTouch?.Invoke(touch.position);
					CheckHit(touch.position);
				}
			}
		}

		public void SetHitTarget(global::UnityEngine.GameObject target, bool isCheckChild = false)
		{
			hitTarget = target;
			_isCheckChild = isCheckChild;
		}

		private void CheckHit(global::UnityEngine.Vector2 touchPoint)
		{
			global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> raycastResults = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
			global::UnityEngine.EventSystems.PointerEventData pointerEventData = new global::UnityEngine.EventSystems.PointerEventData(global::UnityEngine.EventSystems.EventSystem.current);
			pointerEventData.position = touchPoint;
			global::UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerEventData, raycastResults);
			OnHit?.Invoke(IsHit(raycastResults));
		}

		private bool IsHit(global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> raycastResults)
		{
			return raycastResults.Any(_isCheckChild ? ((global::System.Func<global::UnityEngine.EventSystems.RaycastResult, bool>)((global::UnityEngine.EventSystems.RaycastResult x) => x.gameObject.transform.IsChildOf(hitTarget.transform))) : ((global::System.Func<global::UnityEngine.EventSystems.RaycastResult, bool>)((global::UnityEngine.EventSystems.RaycastResult x) =>
			{
				global::UnityEngine.GameObject gameObject = hitTarget;
				return x.gameObject == gameObject;
			})));
		}
	}
}
