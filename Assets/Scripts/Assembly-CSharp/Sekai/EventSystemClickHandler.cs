using Beebyte.Obfuscator;
using CP;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Sekai
{
	public class EventSystemClickHandler : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler
	{
		public const float CLICK_JUDGE_TIME = 0.45f;

		[global::UnityEngine.SerializeField]
		private bool enableDoubleClick;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Events.UnityEvent onClick;

		private float pressTime;

		public global::UnityEngine.Events.UnityEvent OnClickEvent => onClick;

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			pressTime = global::UnityEngine.Time.realtimeSinceStartup;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::UnityEngine.Time.realtimeSinceStartup - pressTime <= 0.45f && (enableDoubleClick || (eventData.clickCount <= 1 && !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CheckAndResetIntervalTime(InputManager.IntervalUseType.Use))))
			{
				onClick.Invoke();
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				pressTime = global::UnityEngine.Time.realtimeSinceStartup;
			}
		}
	}
}
