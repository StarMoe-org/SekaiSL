using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DownloadConfirmDialog : Common2ButtonDialog
	{
		private const string WORD_TOGGLE_1 = "WORD_TOGGLE_1";

		private const string WORD_TOGGLE_2 = "WORD_TOGGLE_2";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fullSizeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh normalSizeText;

		public DownloadSizeType Selected
		{
			get
			{
				object obj = global::System.Enum.ToObject(typeof(DownloadSizeType), toggleGroup.SelectedIndex);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				return (DownloadSizeType)obj;
			}
		}

		public void Setup()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(AssetBundleCategory.StartApp.ToString());
			double num;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitCategoryDownloadInfo(list) >= 1)
			{
				long totalDownloadFileSize = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize;
				num = (float)global::System.Math.Ceiling((float)(double)((long)((ulong)((totalDownloadFileSize >= 0L) ? totalDownloadFileSize : (totalDownloadFileSize + 1048575L)) >> 20 << 20) >> 20) * 10f) / 10f;
			}
			else
			{
				num = 0.0;
			}
			list.Add(AssetBundleCategory.AdditionalVoice.ToString());
			double num2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitCategoryDownloadInfo(list) >= 1)
			{
				long totalDownloadFileSize2 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize;
				num2 = (float)global::System.Math.Ceiling((float)(double)((long)((ulong)((totalDownloadFileSize2 >= 0L) ? totalDownloadFileSize2 : (totalDownloadFileSize2 + 1048575L)) >> 20 << 20) >> 20) * 10f) / 10f;
			}
			else
			{
				num2 = 0.0;
			}
			global::Sekai.UI.CustomTextMesh customTextMesh = fullSizeText;
			customTextMesh.UseWordingKey = false;
			customTextMesh.text = WordingManager.Get("WORD_TOGGLE_1") + $"<color={ColorUtility.FONT_COLOR_PINK.ToColorCode()}>（{num2}MB）</color>";
			global::Sekai.UI.CustomTextMesh customTextMesh2 = normalSizeText;
			customTextMesh2.UseWordingKey = false;
			customTextMesh2.text = WordingManager.Get("WORD_TOGGLE_2") + $"<color={ColorUtility.FONT_COLOR_PINK.ToColorCode()}>（{num}MB）</color>";
			toggleGroup.SelectedIndex = 0;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnSelectDLType()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
		}

		protected override void OnClickOK()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.IsAdditionalVoice = toggleGroup.SelectedIndex == 0;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			onClickOK();
		}
	}
}
