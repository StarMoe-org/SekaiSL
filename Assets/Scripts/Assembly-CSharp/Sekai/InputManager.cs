using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai
{
	public class InputManager : global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>
	{
		public enum IntervalUseType
		{
			None,
			Use
		}

		public enum ControlState
		{
			NoControl,
			Press,
			ClickCheck
		}

		private const float INTERVAL_SEC = 0.2f;

		private const float LONG_PRESS_SEC = 0.4f;

		private float intervalStartTime;

		private float longPressStartTime;

		private float holdPressRegularIntervalSpeed = 0.25f;

		private bool isCountedLongPress;

		private global::UnityEngine.Coroutine longPressCheckCoroutine;

		private global::System.Action onLongPress;

		private global::System.Action onHoldPress;

		private global::UnityEngine.UI.Selectable controlSelectable;

		private global::System.Action onFinishedControlSelectable;

		private bool enableHoldPress;

		public bool ControledSelectable => controlSelectable != null;

		public global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, int> ControlPointerIdDict { get; set; } = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, int>();

		private void Awake()
		{
			InitLongPressCheck();
		}

		public bool CheckIntervalTime()
		{
			return global::UnityEngine.Time.realtimeSinceStartup - intervalStartTime < 0.2f;
		}

		public void ResetIntervalTime()
		{
			intervalStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		}

		public bool CheckAndResetIntervalTime(IntervalUseType intervalType)
		{
			if (intervalType != IntervalUseType.None)
			{
				if (global::UnityEngine.Time.realtimeSinceStartup - intervalStartTime < 0.2f)
				{
					return true;
				}
				intervalStartTime = global::UnityEngine.Time.realtimeSinceStartup;
				return false;
			}
			return false;
		}

		public void StartControlSelectable(global::UnityEngine.UI.Selectable controlSelectable, global::System.Action onFinished)
		{
			this.controlSelectable = controlSelectable;
			onFinishedControlSelectable = onFinished;
		}

		public void FinishControlSelectable()
		{
			global::CP.SystemUtility.SafeCallback(onFinishedControlSelectable);
			controlSelectable = null;
			onFinishedControlSelectable = null;
		}

		internal bool IsControllingSelectable(global::UnityEngine.UI.Selectable selectable)
		{
			return controlSelectable == selectable;
		}

		public void StartLongPressCheck(global::System.Action onLongPress, global::System.Action onHoldPress, bool enableHoldPress)
		{
			this.onLongPress = onLongPress;
			this.onHoldPress = onHoldPress;
			this.enableHoldPress = enableHoldPress;
			isCountedLongPress = true;
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			global::UnityEngine.Coroutine coroutine = longPressCheckCoroutine;
			longPressStartTime = realtimeSinceStartup;
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
				longPressCheckCoroutine = null;
			}
			longPressCheckCoroutine = StartCoroutine(UpdateLongPressCheck());
		}

		public void CancelLongPressCheck()
		{
			InitLongPressCheck();
		}

		private void InitLongPressCheck()
		{
			onLongPress = null;
			global::UnityEngine.Coroutine coroutine = longPressCheckCoroutine;
			isCountedLongPress = false;
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
				longPressCheckCoroutine = null;
			}
		}

		private global::System.Collections.IEnumerator UpdateLongPressCheck()
		{
			while (true)
			{
				if (!isCountedLongPress)
				{
					yield return null;
					continue;
				}
				if (global::UnityEngine.Time.realtimeSinceStartup - longPressStartTime >= 0.4f)
				{
					break;
				}
				yield return null;
			}
			if (enableHoldPress)
			{
				yield return FlareRegularIntervalOnHoldPress();
				yield break;
			}
			global::CP.SystemUtility.SafeCallback(onLongPress);
			InitLongPressCheck();
		}

		private global::System.Collections.IEnumerator FlareRegularIntervalOnHoldPress()
		{
			float duration = 0.25f;
			while (isCountedLongPress && global::UnityEngine.Time.realtimeSinceStartup - longPressStartTime >= 0.4f)
			{
				global::CP.SystemUtility.SafeCallback(onHoldPress);
				yield return global::CP.SystemUtility.WaitForSeconds(duration);
				duration = 0.1f;
			}
		}

		public bool IsPassedLongPressTime()
		{
			if (isCountedLongPress)
			{
				return global::UnityEngine.Time.realtimeSinceStartup - longPressStartTime >= 0.4f;
			}
			return false;
		}

		public bool EnableControledTouchCount()
		{
			// SekaiCP: a mouse click has no touch at all.
			return global::UnityEngine.Input.touchCount <= 1;
		}

		public bool EnableTouchControl(UnityEngine.Object source, global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (ControlPointerIdDict.TryGetValue(source, out var value))
			{
				return eventData.pointerId == value;
			}
			return false;
		}

		public void RegisterTouchControl(UnityEngine.Object source, global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			ControlPointerIdDict[source] = eventData.pointerId;
		}

		public void ReleaseTouchControl(UnityEngine.Object source)
		{
			ControlPointerIdDict.Remove(source);
		}
	}
}
