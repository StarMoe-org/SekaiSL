using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class FinalConfirmationMusicInfo : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsThumbnail jacketThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText titleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform titleShowArea;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage difficultyImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText difficultyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton changeVocalButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject attentionBadgeObj;

		private ChangeVocalSubWindowDialog changeVocalSubWindowDialog;

		private int musicId;

		private int vocalId;

		private MasterMusicAllModel masterMusicAll;

		public int MusicId => musicId;

		public global::System.Action OnChangeVocal { get; set; }

		public void Setup(MasterMusicAllModel masterMusicAll, MasterMusicVocal masterMusicVocal, MusicDifficulty difficulty)
		{
			this.masterMusicAll = masterMusicAll;
			musicId = masterMusicAll.Music.Id;
			LoadThumbnail(vocalId: vocalId = masterMusicVocal.id, all: masterMusicAll.MasterMusicAll);
			UITextUtility.UpdateFittingShowAreaText(masterMusicAll.Music.Title, titleText, titleShowArea);
			SetDifficulty(difficulty);
			int validMusicVocalCount = MusicUtility.GetValidMusicVocalCount(masterMusicAll);
			changeVocalButton.gameObject.SetActive(validMusicVocalCount > 1);
			if (attentionBadgeObj != null)
			{
				bool active = CheckAttention(masterMusicAll.MasterMusicAll);
				attentionBadgeObj.SetActive(active);
			}
		}

		private bool CheckAttention(MasterMusicAll masterMusicAll)
		{
			if (SpecialSeasonUtility.GetCurrentSpecialSeason() != null)
			{
				if (SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal(masterMusicAll) == null)
				{
					return false;
				}
				return !SpecialSeasonUtility.IsReadAprilFoolMusic(masterMusicAll.music.id);
			}
			return false;
		}

		public void SetDifficulty(MusicDifficulty difficulty)
		{
			if (difficultyImage != null && difficultyText != null)
			{
				string difficultyString = MusicUtility.GetDifficultyString(difficulty);
				difficultyText.text = difficultyString;
				difficultyImage.color = ColorUtility.GetDifficultyColor(difficultyString);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickChangeVocal()
		{
			changeVocalSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<ChangeVocalSubWindowDialog>(null, OnClickChangeVocalDialogOK, allowCloseExternal: true, DialogType.ChangeVocalSubWindowDialog);
			changeVocalSubWindowDialog.Setup(musicId, vocalId);
			if (attentionBadgeObj != null && attentionBadgeObj.activeSelf)
			{
				SpecialSeasonUtility.SetAsReadAprilFoolMusic(musicId);
				attentionBadgeObj.SetActive(value: false);
			}
		}

		public void CloseChangeVocalDialog()
		{
			if (changeVocalSubWindowDialog != null)
			{
				changeVocalSubWindowDialog.Close();
			}
		}

		private void OnClickChangeVocalDialogOK()
		{
			vocalId = changeVocalSubWindowDialog.SelectVocalId;
			LoadThumbnail(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId), vocalId);
			MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(vocalId);
			MusicSettingDataList musicSettingDataList = MusicSettingDataList.LoadFromStorage();
			musicSettingDataList.GetOrCreateSettingData(musicId).VocalId = vocalId;
			MusicSettingDataList.SaveToStorage(musicSettingDataList);
			if (SpecialSeasonUtility.IsAprilFool())
			{
				if (!SpecialSeasonUtility.GetAprilFoolVocalId(musicId).HasValue)
				{
					global::CP.SystemUtility.SafeCallback(OnChangeVocal);
					return;
				}
				SpecialSeasonUtility.SetAprilFoolVocalId(musicId, vocalId);
			}
			global::CP.SystemUtility.SafeCallback(OnChangeVocal);
		}

		private void LoadThumbnail(MasterMusicAll all, int vocalId)
		{
			(string, string) jacketVariableResourceInfo = MusicUtility.GetJacketVariableResourceInfo(all, vocalId);
			jacketThumbnail.Load(jacketVariableResourceInfo.Item1, jacketVariableResourceInfo.Item2);
		}

		public int GetVocalId()
		{
			return MusicUtility.GetDefaultVocalIfChanged(vocalId, masterMusicAll);
		}
	}
}
