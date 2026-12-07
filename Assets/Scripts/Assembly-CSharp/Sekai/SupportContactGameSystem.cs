using System;
using System.Collections.Generic;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SupportContactGameSystem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private SupportContactCommonParts _commonParts;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _dateTimeParts;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _screenParts;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _contentsParts;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _emptyFieldWarning;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _sendButton;

		private global::System.Collections.Generic.List<global::Sekai.SupportContactItemParts> _partsList;

		private global::System.Action<string, string> _onSucceededValidation;

		private bool isInitialized;

		public void Initialize(global::System.Action<string, string> onSucceededValidation)
		{
			_commonParts.Initialize();
			if (!isInitialized)
			{
				_onSucceededValidation = onSucceededValidation;
				_titleText.SetText(WordingManager.Get("WORD_CONTACT_FORM_TITLE_GAME_SYSTEM"));
				_partsList = new global::System.Collections.Generic.List<global::Sekai.SupportContactItemParts>();
				_dateTimeParts.Initialize(WordingManager.Get("WORD_CONTACT_DATETIME_OCCURRENCE"), SupportContactItemParts.PartsType.DateTimeDropDown, null, isMust: true);
				_screenParts.Initialize(WordingManager.Get("WORD_CONTACT_SCREEN_OCCURRENCE"), SupportContactItemParts.PartsType.InputField, null, isMust: true);
				_contentsParts.Initialize(WordingManager.Get("WORD_CONTACT_CONTENTS"), SupportContactItemParts.PartsType.InputFieldLarge, null, isMust: true);
				_partsList.Add(_dateTimeParts);
				_partsList.Add(_screenParts);
				_partsList.Add(_contentsParts);
				_sendButton.RemoveAllAndAddListener(OnClickSend);
				isInitialized = true;
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void OnClickSend()
		{
			string text = _commonParts.GetContents();
			foreach (SupportContactItemParts parts in _partsList)
			{
				if (parts._IsMust && string.IsNullOrEmpty(parts.GetContents()))
				{
					_emptyFieldWarning.gameObject.SetActive(value: true);
					return;
				}
				text = text + parts.Title.Replace("\r\n", "").Replace("\n", "") + " : " + parts.GetContents() + "\n";
			}
			_emptyFieldWarning.gameObject.SetActive(value: false);
			_onSucceededValidation?.Invoke(_titleText.Text, text);
		}
	}
}
