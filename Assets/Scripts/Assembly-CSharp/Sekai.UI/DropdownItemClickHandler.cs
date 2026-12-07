using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.UI
{
	public class DropdownItemClickHandler : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler
	{
		private global::System.Action onClickCallback;

		public void SetCallback(global::System.Action callback)
		{
			onClickCallback = callback;
		}

		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			onClickCallback?.Invoke();
		}
	}
}
