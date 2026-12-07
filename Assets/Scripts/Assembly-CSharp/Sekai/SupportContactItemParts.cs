using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class SupportContactItemParts : global::UnityEngine.MonoBehaviour
	{
		public enum PartsType
		{
			Text,
			InputField,
			InputFieldLarge,
			DropDown,
			DateTimeDropDown
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _textContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _textContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _mustLabel;

		[global::UnityEngine.SerializeField]
		private ScrollableInputField _inputField;

		[global::UnityEngine.SerializeField]
		private ScrollableInputField _inputFieldLarge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _dropDown;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _dropDownRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _dropDownPlaceholderText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _dropDownLabelText;

		[global::UnityEngine.SerializeField]
		private UIPartsDateTimeDropDown _dateTimeDropDown;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _inputFieldLayoutElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _rightComponentLayoutElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _dropDownLayoutElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup _layoutGroup;

		public string Title
		{
			get
			{
				string text = _titleText.text;
				return (text != null) ? text : "";
			}
		}

		public PartsType _Type { get; private set; }

		public bool _IsMust { get; private set; }

		public void Initialize(string title, PartsType type, global::System.Collections.Generic.List<string> contents, bool isMust = false, int width = 640)
		{
			global::Sekai.UI.CustomTextMesh titleText = _titleText;
			_Type = type;
			_IsMust = isMust;
			titleText.text = title;
			_mustLabel.gameObject.SetActive(isMust);
			DisableParts();
			if ((uint)type <= 4u)
			{
				switch (type)
				{
				case PartsType.DateTimeDropDown:
				{
					global::System.DateTime now = global::System.DateTime.Now;
					_dateTimeDropDown.gameObject.SetActive(value: true);
					_dateTimeDropDown.Setup(now);
					_layoutGroup.padding.top = 34;
					break;
				}
				case PartsType.DropDown:
					_dropDownRoot.gameObject.SetActive(value: true);
					_dropDown.ClearOptions();
					_dropDown.AddOptions(contents);
					_dropDownPlaceholderText.gameObject.SetActive(value: true);
					_dropDown.SetOnSelectCallback(() =>
					{
						_dropDownLabelText.gameObject.SetActive(value: true);
						_dropDownPlaceholderText.gameObject.SetActive(value: false);
					});
					_dropDownLayoutElement.minWidth = width;
					_dropDownLayoutElement.preferredWidth = width;
					break;
				case PartsType.InputFieldLarge:
					_inputFieldLarge.gameObject.SetActive(value: true);
					_rightComponentLayoutElement.preferredHeight = 254f;
					break;
				case PartsType.InputField:
					_inputField.gameObject.SetActive(value: true);
					_inputFieldLayoutElement.minWidth = width;
					_inputFieldLayoutElement.preferredWidth = width;
					break;
				default:
				{
					_textContentRoot.gameObject.SetActive(value: true);
					_textContent.SetText(contents.FirstOrDefault());
					global::UnityEngine.RectTransform rectTransform = _textContent.rectTransform;
					global::UnityEngine.Vector2 sizeDelta = _textContent.rectTransform.sizeDelta;
					rectTransform.sizeDelta = new global::UnityEngine.Vector2
					{
						x = width,
						y = sizeDelta.y
					};
					break;
				}
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"想定外のPartsType: {type}");
			}
		}

		public string GetContents()
		{
			PartsType partsType = _Type;
			ScrollableInputField scrollableInputField;
			if ((uint)partsType <= 4u)
			{
				switch (partsType)
				{
				case PartsType.DateTimeDropDown:
					if (!string.IsNullOrEmpty(_dateTimeDropDown.YearString))
					{
						if (string.IsNullOrEmpty(_dateTimeDropDown.MonthString))
						{
							return string.Empty;
						}
						if (string.IsNullOrEmpty(_dateTimeDropDown.DayString))
						{
							return string.Empty;
						}
						return _dateTimeDropDown.YearString + "/" + _dateTimeDropDown.MonthString + "/" + _dateTimeDropDown.DayString + " " + _dateTimeDropDown.DateTime;
					}
					return string.Empty;
				case PartsType.DropDown:
					if (_dropDownPlaceholderText.isActiveAndEnabled)
					{
						return string.Empty;
					}
					return _dropDown.captionText.text;
				case PartsType.InputFieldLarge:
					scrollableInputField = _inputFieldLarge;
					goto IL_02c7;
				case PartsType.InputField:
					scrollableInputField = _inputField;
					goto IL_02c7;
				default:
					{
						return _textContent.text;
					}
					IL_02c7:
					return scrollableInputField.GetText();
				}
			}
			global::CP.LogUtility.LogError($"想定外のtype: {partsType}");
			return "";
		}

		private void DisableParts()
		{
			_dropDownLabelText.gameObject.SetActive(value: false);
			_dropDownPlaceholderText.gameObject.SetActive(value: false);
			_textContentRoot.gameObject.SetActive(value: false);
			_inputField.gameObject.SetActive(value: false);
			_inputFieldLarge.gameObject.SetActive(value: false);
			_dateTimeDropDown.gameObject.SetActive(value: false);
			_dropDownRoot.gameObject.SetActive(value: false);
		}
	}
}
