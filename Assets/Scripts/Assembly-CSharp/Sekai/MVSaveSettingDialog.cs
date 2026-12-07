using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MVSaveSettingDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleGroupBy3dMV;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleGroupBy2dMV;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleGroupByOriginalMV;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh totalDeleteSizeText;

		public void Setup(global::System.Action<int, int, int, double> onOk, int toggleIndexBy3DMV, int toggleIndexBy2DMV, int toggleIndexByOriginalMV)
		{
			toggleGroupBy3dMV.SelectedIndex = toggleIndexBy3DMV;
			toggleGroupBy2dMV.SelectedIndex = toggleIndexBy2DMV;
			toggleGroupByOriginalMV.SelectedIndex = toggleIndexByOriginalMV;
			positiveButton.onClick.AddListener(() =>
			{
				double arg = global::System.Math.Round(global::System.Math.Ceiling((double)MVSaveSettingUtility.GetAllCacheMVTotalSize((MVCacheSettingType)toggleGroupBy3dMV.SelectedIndex, (MVCacheSettingType)toggleGroupBy2dMV.SelectedIndex, (MVCacheSettingType)toggleGroupByOriginalMV.SelectedIndex) * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero);
				onOk?.Invoke(toggleGroupBy3dMV.SelectedIndex, toggleGroupBy2dMV.SelectedIndex, toggleGroupByOriginalMV.SelectedIndex, arg);
			});
			toggleGroupBy3dMV.OnSelectedIndexChanged = (int i) =>
			{
				SetupTotalDeleteSizeText();
			};
			toggleGroupBy2dMV.OnSelectedIndexChanged = (int i) =>
			{
				SetupTotalDeleteSizeText();
			};
			toggleGroupByOriginalMV.OnSelectedIndexChanged = (int i) =>
			{
				SetupTotalDeleteSizeText();
			};
			SetupTotalDeleteSizeText();
		}

		private void SetupTotalDeleteSizeText()
		{
			double num = global::System.Math.Round(global::System.Math.Ceiling((double)MVSaveSettingUtility.GetAllCacheMVTotalSize((MVCacheSettingType)toggleGroupBy3dMV.SelectedIndex, (MVCacheSettingType)toggleGroupBy2dMV.SelectedIndex, (MVCacheSettingType)toggleGroupByOriginalMV.SelectedIndex) * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero);
			global::Sekai.UI.CustomTextMesh customTextMesh = totalDeleteSizeText;
			object[] array = new object[1];
			object obj = num;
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
