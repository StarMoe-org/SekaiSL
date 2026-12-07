using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AnotherVocalArchiveDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh musicName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh vocalText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject resetTargetContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _artistName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _textureLoader;

		private string soundBundleName = string.Empty;

		private string soundFileName = string.Empty;

		private MasterMusicAll musicAllData;

		private MasterMusicVocalModel vocal;

		public void Setup(int musicId, int vocalId, bool isLockItem)
		{
			musicAllData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			vocal = new MasterMusicVocalModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(vocalId));
			UpdateItemInfo();
			soundBundleName = AssetBundleNames.GetMusicShortName(vocal.AssetBundleName);
			soundFileName = AssetBundleNames.GetMusicShortFileName(vocal.AssetBundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleAsync(soundBundleName, OnFinishedLoadBGM);
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			(string, string) jacketVariableResourceInfo = MusicUtility.GetJacketVariableResourceInfo(masterMusicAll, vocalId);
			if (_textureLoader != null)
			{
				_textureLoader.Load(jacketVariableResourceInfo.Item1, jacketVariableResourceInfo.Item2);
			}
			global::Sekai.UI.CustomTextMesh artistName = _artistName;
			string text = masterMusicAll?.ArtistName;
			if (text == null)
			{
				text = string.Empty;
			}
			artistName.text = text;
		}

		private void OnFinishedLoadBGM(bool isSuccess)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PushBGM(soundFileName);
		}

		private void UpdateItemInfo()
		{
			MasterMusic music = musicAllData.music;
			musicName.text = music.title;
			vocalText.text = MusicUtility.GetVocalOrHyphenText(vocal);
			RefreshLayoutGroup();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			base.Close();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(soundBundleName, 0.25f);
			uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PopBGM();
			OutGameController.Instance.SetupBeatSync();
		}

		private async global::Cysharp.Threading.Tasks.UniTask RefreshLayoutGroup()
		{
			while (true)
			{
				resetTargetContent.SetActive(value: false);
				resetTargetContent.SetActive(value: true);
				if (currentState == DialogState.Show)
				{
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			}
		}
	}
}
