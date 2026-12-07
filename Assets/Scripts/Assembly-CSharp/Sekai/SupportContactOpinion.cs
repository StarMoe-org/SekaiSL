using System;
using System.Collections.Generic;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SupportContactOpinion : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private SupportContactCommonParts _commonParts;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _opinionParts;

		private global::System.Collections.Generic.List<global::Sekai.SupportContactItemParts> _partsList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _emptyFieldWarning;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _sendButton;

		private global::System.Action<string, string> _onSucceededValidation;

		private bool isInitialized;

		public void Initialize(global::System.Action<string, string> onSucceededValidation)
		{
			_commonParts.Initialize();
			if (!isInitialized)
			{
				_onSucceededValidation = onSucceededValidation;
				_titleText.SetText(WordingManager.Get("WORD_CONTACT_FORM_TITLE_OPINION"));
				_partsList = new global::System.Collections.Generic.List<global::Sekai.SupportContactItemParts>();
				_opinionParts.Initialize(WordingManager.Get("WORD_CONTACT_OPINION"), SupportContactItemParts.PartsType.InputFieldLarge, null, isMust: true);
				_partsList.Add(_opinionParts);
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
