using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCanvasBonusIcon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton canvasBonusIconButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform canvasBonusNotCreateLabelRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform canvasBonusCreatedLabelRoot;

		public void Initialize(bool isCreatedCanvas)
		{
			canvasBonusCreatedLabelRoot.gameObject.SetActive(isCreatedCanvas);
			canvasBonusNotCreateLabelRoot.gameObject.SetActive(!isCreatedCanvas);
			canvasBonusIconButton.RemoveAllAndAddListener(ShowCanvasBonusDetailDialog);
		}

		private void ShowCanvasBonusDetailDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_CANVAS_BONUS", "MSG_CANVAS_BONUS_DIALOG_DESCRIPTION", "WORD_CLOSE", null);
		}
	}
}
