using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai
{
	public class CustomUGUILegacyDropdown : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Dropdown _dropdown;

		private global::System.Action<int> _onSelectedItem;

		public void Setup(global::System.Action<int> onSelectedItem)
		{
			_onSelectedItem = onSelectedItem;
			AddClickObservationEvent();
		}

		public void UpdateDropdownContents(global::System.Collections.Generic.List<global::UnityEngine.UI.Dropdown.OptionData> options, int selectIndex, string captionText = "")
		{
			_dropdown.options = options;
			_dropdown.value = selectIndex;
			if (!string.IsNullOrEmpty(captionText))
			{
				_dropdown.captionText.text = captionText;
			}
		}

		public void SetCaptionText(string captionText)
		{
			_dropdown.captionText.text = captionText;
		}

		public global::UnityEngine.UI.Dropdown.OptionData GetSelectedOption()
		{
			return _dropdown.options[_dropdown.value];
		}

		private void AddClickObservationEvent()
		{
			global::UnityEngine.EventSystems.EventTrigger eventTrigger = _dropdown.gameObject.GetComponent<global::UnityEngine.EventSystems.EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = _dropdown.gameObject.AddComponent<global::UnityEngine.EventSystems.EventTrigger>();
			}
			if (!(eventTrigger == null))
			{
				global::UnityEngine.EventSystems.EventTrigger.Entry entry = new global::UnityEngine.EventSystems.EventTrigger.Entry();
				entry.eventID = global::UnityEngine.EventSystems.EventTriggerType.PointerClick;
				entry.callback.AddListener((global::UnityEngine.EventSystems.BaseEventData _) =>
				{
					WaitSelectDropdownItem().Forget();
				});
				eventTrigger.triggers.Add(entry);
			}
		}

		private void OnDropdownClicked()
		{
			WaitSelectDropdownItem().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitSelectDropdownItem()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(cancellationToken: gameObject.GetCancellationTokenOnDestroy(), predicate: () => _dropdown.transform.Find("Dropdown List") != null);
			_onSelectedItem?.Invoke(_dropdown.value);
		}
	}
}
