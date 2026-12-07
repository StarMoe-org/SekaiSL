using System;
using CP.Extensions;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class FreeWordFilterContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh inputField;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _searchIconObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _clearTextButton;

		public global::System.Action<string> OnFiltered;

		public string FreeWord => inputField.text;

		public bool IsFiltered => !string.IsNullOrEmpty(inputField.text);

		public bool IsInputFieldTextEmptyHide { get; set; }

		private void Awake()
		{
			global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = inputField;
			customInputFieldTextMesh.SetAllowEmpty(isAllow: true);
			customInputFieldTextMesh.onValueChanged.AddListener(OnValueChanged);
			inputField.onEndEdit.AddListener(OnEndEdit);
			inputField.onSubmit.AddListener(OnEndEdit);
			_clearTextButton?.RemoveAllAndAddListener(() =>
			{
				Clear();
				OnEndEdit(string.Empty);
			});
			Clear();
		}

		public void SetEnable(bool enable)
		{
			inputField.enabled = enable;
		}

		private void SwitchActiveSearchIconAndClearTextButton(bool isInputTextEmpty)
		{
			if (!(_clearTextButton == null))
			{
				_searchIconObject.SetActive(isInputTextEmpty);
				_clearTextButton?.SetActive(!isInputTextEmpty);
			}
		}

		private void OnValueChanged(string text)
		{
			SetActiveTextComponentIfNeeded(text);
		}

		private void SetActiveTextComponentIfNeeded(string text)
		{
			if (IsInputFieldTextEmptyHide)
			{
				inputField.textComponent.gameObject.SetActive(!text.IsNullOrEmpty());
			}
		}

		private void OnEndEdit(string text)
		{
			inputField.OnEndEdit(text);
			SwitchActiveSearchIconAndClearTextButton(text.IsNullOrEmpty());
			SetActiveTextComponentIfNeeded(text);
			OnFiltered?.Invoke(text);
		}

		public void Clear()
		{
			inputField.SetTextWithoutNotify(string.Empty);
			SwitchActiveSearchIconAndClearTextButton(isInputTextEmpty: true);
		}

		public void SetText(string text)
		{
			inputField.SetTextWithoutNotify(text);
			SetActiveTextComponentIfNeeded(text);
			SwitchActiveSearchIconAndClearTextButton(text.IsNullOrEmpty());
		}
	}
}
