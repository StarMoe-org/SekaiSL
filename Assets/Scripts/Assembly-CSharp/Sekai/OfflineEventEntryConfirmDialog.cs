using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class OfflineEventEntryConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh entryIdText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton copyEntryIdButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh copyEntryIdButtonText;

		public void Setup(string entryId)
		{
			entryIdText.text = entryId;
			copyEntryIdButton.enabled = true;
			copyEntryIdButtonText.SetWordingText("WORD_COPY_ENTRY_ID");
		}

		public void SetOnClickCopyButton(global::System.Action action)
		{
			copyEntryIdButton.RemoveAllAndAddListener(action);
		}

		public void SetEnableCopyIdButton(bool enabled)
		{
			copyEntryIdButton.enabled = enabled;
		}

		public void SetCopyButtonText(string text)
		{
			copyEntryIdButtonText.text = text;
		}
	}
}
