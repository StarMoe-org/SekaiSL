using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Scrollbar")]
	public class CustomScrollbar : global::UnityEngine.UI.Scrollbar
	{
		public global::UnityEngine.Events.UnityEvent<global::UnityEngine.EventSystems.PointerEventData> OnPointerDownEvent = new global::UnityEngine.Events.UnityEvent<global::UnityEngine.EventSystems.PointerEventData>();

		public global::UnityEngine.Events.UnityEvent<global::UnityEngine.EventSystems.PointerEventData> OnPointerUpEvent = new global::UnityEngine.Events.UnityEvent<global::UnityEngine.EventSystems.PointerEventData>();

		protected override void Awake()
		{
			base.Awake();
			CustomSelectableDefine.SetDefalutValue(this);
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			OnPointerDownEvent.Invoke(eventData);
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			OnPointerUpEvent.Invoke(eventData);
		}

		protected override void OnDestroy()
		{
			OnPointerDownEvent.RemoveAllListeners();
			OnPointerUpEvent.RemoveAllListeners();
		}
	}
}
