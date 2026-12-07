using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicSaveNumSettingConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _saveNumText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalDeleteSizeText;

		public void Setup(string saveNumText, double totalReduceSize)
		{
			_saveNumText.SetText(saveNumText);
			global::Sekai.UI.CustomTextMesh totalDeleteSizeText = _totalDeleteSizeText;
			object[] array = new object[1];
			object obj = totalReduceSize;
			if (obj != null)
			{
				array[0] = obj;
				totalDeleteSizeText.SetWordingText("MSG_MV_DELETE_TOTAL_SIZE", array);
			}
			else
			{
				array[0] = obj;
				totalDeleteSizeText.SetWordingText("MSG_MV_DELETE_TOTAL_SIZE", array);
			}
		}
	}
}
