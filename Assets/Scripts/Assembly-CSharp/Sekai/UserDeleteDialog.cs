using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.Account;

using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UserDeleteDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh playerIDText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh playerNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh rankText;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox checkBox;

		public void Setup()
		{
			positiveButton.CoverImage.gameObject.SetActive(value: true);
			positiveButton.interactable = false;
			checkBox.OnCheckValueChanged = (bool isOn) =>
			{
				global::UnityEngine.GameObject gameObject = positiveButton.CoverImage.gameObject;
				if (gameObject is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject.SetActive(!isOn);
				positiveButton.interactable = isOn;
			};
			onClickOK = CheckLinkPlatform;
			playerNameText.text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.name;
			rankText.text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.rank.ToString();
			playerIDText.text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId.ToString();
		}

		private void CheckLinkPlatform()
		{
			CreateAccountDeleteService(() =>
			{
				DeleteCache();
				ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_COMPRETE_DELETE_USER"));
			}, ShowFailedAccountDeleteDialog)?.DeleteAccount();
		}

		private void DeleteCache()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.DeleteMasterCache();
			global::System.Collections.Generic.List<global::System.Type> list = new global::System.Collections.Generic.List<global::System.Type>();
			
			PersistentDataUtility.DeleteAllDataWithIgnore(list);
			ApplicationLocalSettings.DeleteCache();
			ACLocalCacheData.DeleteCache();
			
			MusicSettingDataList.DeleteCache();
			
			ReadHistoryData.DeleteCache();
			UsageHistoryData.DeleteCache();
			
			
			UserMvDeckData.DeleteCache();
			StampViewLocalSetting.DeleteCache();
			MVOnlyDeckCacheData.DeleteCache();
			
			DeckCardOrderLocalSettings.DeleteCache();
			global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Delete();
		}

		private void ShowFailedAccountDeleteDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_API_CLIENT_ERROR", "WORD_OK", null, DisplayLayerType.Layer_Overlay);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.Account.AccountDeleteServiceBase CreateAccountDeleteService(global::System.Action onSucceeded, global::System.Action onFailed)
		{
			return new global::Sekai.Account.AndroidAccountDeleteService(onSucceeded, onFailed);
		}
	}
}
