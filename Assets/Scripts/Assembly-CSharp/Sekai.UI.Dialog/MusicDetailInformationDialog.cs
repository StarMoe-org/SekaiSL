using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI.Dialog.MusicDetail;
using UnityEngine;

namespace Sekai.UI.Dialog
{
	public sealed class MusicDetailInformationDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.DialogSetting dialogSetting;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] pages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton playFreeLiveButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject playFreeLiveLockedHint;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject playMvLockedHint;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh playFreeLiveLockedHintText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh playMvLockedHintText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.Dialog.MusicDetail.MusicInformationPage musicInformationPage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.Dialog.MusicDetail.VocalVersionPage vocalVersionPage;

		private int cachedMusicId;

		private int cachedVocalId;

		private int activePageIndex;

		public event global::System.Action<int> PlayFreeLive;

		public event global::System.Action<int, int> PlayMusicVideo;

		public void Setup(int eventId, int musicId)
		{
			musicInformationPage.Initialize(musicId);
			vocalVersionPage.Initialize(musicId, Close);
			toggleGroup.OnSelectedIndexChanged = OnChangeTabPageIndex;
			global::UnityEngine.GameObject[] array = pages;
			activePageIndex = 0;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].SetActive(value: false);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			pages[activePageIndex].SetActive(value: true);
			global::Sekai.MasterMusicAllModel masterMusicAllModel = new global::Sekai.MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId));
			(bool, global::Sekai.MasterReleaseCondition) tuple = global::Sekai.EventUtility.CheckEventRelatedMusicInformationReleased(eventId, musicId);
			global::Sekai.MasterMusicVocalModel masterMusicVocal = global::Sekai.MusicUtility.GetMasterMusicVocal(masterMusicAllModel);
			string musicShortName = global::Sekai.AssetBundleNames.GetMusicShortName(masterMusicVocal.AssetBundleName);
			string soundFileName = global::Sekai.AssetBundleNames.GetMusicShortFileName(masterMusicVocal.AssetBundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleAsync(musicShortName, (bool success) =>
			{
				if (success)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PushBGM(soundFileName, 0.25f, isSameBGMRewind: false, null, isFadeLoop: true);
				}
			});
			positiveButton.enabled = tuple.Item1;
			playFreeLiveButton.enabled = tuple.Item1;
			playMvLockedHint.SetActive(!tuple.Item1);
			playFreeLiveLockedHint.SetActive(!tuple.Item1);
			if (!tuple.Item1)
			{
				playMvLockedHintText.text = tuple.Item2.sentence;
				playFreeLiveLockedHintText.text = tuple.Item2.sentence;
			}
			bool flag = masterMusicAllModel.Music.Categories.Any((global::Sekai.MusicCategory x) => (uint)x <= 4u && ((19u >> (int)x) & 1) != 0);
			positiveButton.gameObject.SetActive(flag);
			AdjustFooterButtonSize(flag);
			playFreeLiveButton.onClick.RemoveAllListeners();
			playFreeLiveButton.onClick.AddListener(OnClickPlayFreeLive);
			cachedMusicId = musicId;
			cachedVocalId = masterMusicVocal.Id;
		}

		protected override async void OnClickOK()
		{
			int musicId = cachedMusicId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicUtility).TypeHandle);
			if (global::Sekai.MusicUtility.HasSpecifiedMusic(musicId))
			{
				base.OnClickOK();
				this.PlayMusicVideo?.Invoke(cachedMusicId, cachedVocalId);
				return;
			}
			global::Sekai.MusicDialogUtility.ReceiveMusicFromPresentBox(cachedMusicId, () =>
			{
				base.OnClickOK();
				global::System.Action<int, int> action = this.PlayMusicVideo;
				if (action != null)
				{
					action(arg1: cachedMusicId, arg2: cachedVocalId);
				}
			}).Forget();
		}

		private async void OnClickPlayFreeLive()
		{
			int musicId = cachedMusicId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicUtility).TypeHandle);
			if (global::Sekai.MusicUtility.HasSpecifiedMusic(musicId))
			{
				this.PlayFreeLive?.Invoke(cachedMusicId);
				Close();
				return;
			}
			global::Sekai.MusicDialogUtility.ReceiveMusicFromPresentBox(cachedMusicId, () =>
			{
				this.PlayFreeLive?.Invoke(cachedMusicId);
				Close();
			}).Forget();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			base.Close();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PopBGM();
		}

		private void OnChangeTabPageIndex(int index)
		{
			pages[activePageIndex].SetActive(value: false);
			pages[index].SetActive(value: true);
			activePageIndex = index;
		}

		private void AdjustFooterButtonSize(bool has3dMv)
		{
			positiveButton.gameObject.SetActive(has3dMv);
			dialogSetting.SetButtonSize(has3dMv ? global::Sekai.UI.UIPartsCommonButton.SizeEnum.M : global::Sekai.UI.UIPartsCommonButton.SizeEnum.L);
		}
	}
}
