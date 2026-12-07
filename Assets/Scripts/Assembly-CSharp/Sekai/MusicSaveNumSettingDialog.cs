using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicSaveNumSettingDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _toggleGroupMusicSaveNum;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalDeleteSizeText;

		private global::System.Action<global::Sekai.MusicCacheNumType> _onClickOK;

		private global::System.Action<global::Sekai.MusicCacheNumType> _onSelectCacheNumTypeToggle;

		public void Setup(MusicCacheNumType cacheNumType, double totalDeleteSize, global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicCacheNumType, string> toggleCaptions, global::System.Action<global::Sekai.MusicCacheNumType> onClickOK, global::System.Action<global::Sekai.MusicCacheNumType> onSelectCacheNumTypeToggle)
		{
			_onClickOK = onClickOK;
			_onSelectCacheNumTypeToggle = onSelectCacheNumTypeToggle;
			InitializeToggle(cacheNumType, toggleCaptions);
			UpdateTotalDeleteSizeText(totalDeleteSize);
		}

		private void InitializeToggle(MusicCacheNumType cacheNumType, global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicCacheNumType, string> toggleCaptions)
		{
			_toggleGroupMusicSaveNum.SelectedIndex = ConvertCacheNumTypeToToggleIndex(cacheNumType);
			_toggleGroupMusicSaveNum.OnSelectedIndexChanged = OnSelectedIndexChanged;
			foreach (MusicCacheNumType key in toggleCaptions.Keys)
			{
				int index = ConvertCacheNumTypeToToggleIndex(key);
				_toggleGroupMusicSaveNum.IndexToggles[index].SetCaptionText(toggleCaptions[key]);
			}
		}

		public void UpdateTotalDeleteSizeText(double totalDeleteSize)
		{
			global::Sekai.UI.CustomTextMesh totalDeleteSizeText = _totalDeleteSizeText;
			object[] array = new object[1];
			object obj = totalDeleteSize;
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

		protected override void OnClickOK()
		{
			base.OnClickOK();
			_onClickOK?.Invoke(ConvertToggleIndexToCacheNumType(_toggleGroupMusicSaveNum.SelectedIndex));
		}

		private void OnSelectedIndexChanged(int index)
		{
			UpdateTotalDeleteSizeText(index);
			_onSelectCacheNumTypeToggle?.Invoke(ConvertToggleIndexToCacheNumType(_toggleGroupMusicSaveNum.SelectedIndex));
		}

		private int ConvertCacheNumTypeToToggleIndex(MusicCacheNumType cacheNumType)
		{
			if ((uint)cacheNumType < 5u)
			{
				return (int)cacheNumType;
			}
			global::CP.LogUtility.LogError($"不正な楽曲アセット保存数のタイプです > {cacheNumType}");
			return 4;
		}

		private MusicCacheNumType ConvertToggleIndexToCacheNumType(int index)
		{
			if ((uint)index < 5u)
			{
				return (MusicCacheNumType)index;
			}
			global::CP.LogUtility.LogError($"不正な楽曲アセット保存数のIndexです > {index}");
			return MusicCacheNumType.MusicsAll;
		}
	}
}
