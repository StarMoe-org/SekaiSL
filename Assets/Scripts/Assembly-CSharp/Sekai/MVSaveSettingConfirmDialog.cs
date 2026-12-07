using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MVSaveSettingConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh totalDeleteSizeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh mvSaveSettingBy3dText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh mvSaveSettingBy2dText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh mvSaveSettingByOriginalText;

		public void Setup(int cacheSettingToggleIndexBy3DMV, int cacheSettingToggleIndexBy2DMV, int cacheSettingToggleIndexByOriginalMV, double deleteTotalMVSize)
		{
			mvSaveSettingBy3dText.text = MVSaveSettingUtility.ConvertMVCacheSettingTypeToSettingText((MVCacheSettingType)cacheSettingToggleIndexBy3DMV);
			mvSaveSettingBy2dText.text = MVSaveSettingUtility.ConvertMVCacheSettingTypeToSettingText((MVCacheSettingType)cacheSettingToggleIndexBy2DMV);
			mvSaveSettingByOriginalText.text = MVSaveSettingUtility.ConvertMVCacheSettingTypeToSettingText((MVCacheSettingType)cacheSettingToggleIndexByOriginalMV);
			global::Sekai.UI.CustomTextMesh customTextMesh = totalDeleteSizeText;
			object[] array = new object[1];
			object obj = deleteTotalMVSize;
			if (obj != null)
			{
				array[0] = obj;
				customTextMesh.SetWordingText("MSG_MV_DELETE_TOTAL_SIZE", array);
			}
			else
			{
				array[0] = obj;
				customTextMesh.SetWordingText("MSG_MV_DELETE_TOTAL_SIZE", array);
			}
		}
	}
}
