using System;
using CP;
using CP.Extensions;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai
{
	public class EditBookMarkNameView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh nameInputField;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject notEditableBg;

		private string bookMarkName = string.Empty;

		public global::System.Action<string> onValueChanged;

		public string Value
		{
			get
			{
				return nameInputField.text;
			}
			set
			{
				nameInputField.text = value;
			}
		}

		public void Setup(string defaultBookMarkName)
		{
			SetupBookMarkName(defaultBookMarkName);
			nameInputField.enabled = true;
			notEditableBg.SetActive(value: true);
			nameInputField.text = bookMarkName;
		}

		private void Awake()
		{
			nameInputField.onEndEdit.AddListener(OnEndEditNameAsync);
			nameInputField.contentType = global::TMPro.TMP_InputField.ContentType.Custom;
			nameInputField.lineType = global::TMPro.TMP_InputField.LineType.SingleLine;
			nameInputField.inputType = global::TMPro.TMP_InputField.InputType.Standard;
			nameInputField.keyboardType = global::UnityEngine.TouchScreenKeyboardType.NamePhonePad;
			nameInputField.characterValidation = global::TMPro.TMP_InputField.CharacterValidation.None;
		}

		private void SetupBookMarkName(string word)
		{
			if (word.IsNullOrEmpty())
			{
				bookMarkName = string.Empty;
			}
			bookMarkName = word;
		}

		private void OnEndEditNameAsync(string newName)
		{
			bookMarkName = newName;
			nameInputField.text = newName;
			global::CP.SystemUtility.SafeCallback(onValueChanged, newName);
		}
	}
}
