using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AnotherVocalArchiveLockSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _musicName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _vocalText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _anotherVocalButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _jacketLoader;

		private string _soundBundleName = string.Empty;

		private string _soundFileName = string.Empty;

		private MasterMusicAll _musicAllData;

		private MasterMusicVocalModel _vocal;

		public void Setup(int musicId, int vocalId)
		{
			_musicAllData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			_vocal = new MasterMusicVocalModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(vocalId));
			UpdateItemInfo();
			_soundBundleName = AssetBundleNames.GetMusicShortName(_vocal.AssetBundleName);
			_soundFileName = AssetBundleNames.GetMusicShortFileName(_vocal.AssetBundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleAsync(_soundBundleName, OnFinishedLoadBGM);
			(string, string) jacketVariableResourceInfo = MusicUtility.GetJacketVariableResourceInfo(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId), vocalId);
			if (_jacketLoader != null)
			{
				_jacketLoader.Load(jacketVariableResourceInfo.Item1, jacketVariableResourceInfo.Item2);
			}
			_anotherVocalButton.RemoveAllAndAddListener(OnClickAnotherVocalButton);
		}

		private void OnFinishedLoadBGM(bool isSuccess)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PushBGM(_soundFileName);
		}

		private void UpdateItemInfo()
		{
			MasterMusic music = _musicAllData.music;
			_musicName.text = music.title;
			_vocalText.text = MusicUtility.GetVocalOrHyphenText(_vocal);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			base.Close();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(_soundBundleName, 0.25f);
			uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PopBGM();
			OutGameController.Instance.SetupBeatSync();
		}

		private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue = null)
		{
			ScreenManager.Instance.ChangeUIScreen(MenuScreenType.Home);
			
		}

		private void OnClickAnotherVocalButton()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
			if (masterShopMap != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>.ValueCollection values = masterShopMap.Values;
				if (values == null)
				{
					global::UnityEngine.Debug.LogError("not found shop. shop type: music_vocal");
					return;
				}
				MasterShop masterShop = values.FirstOrDefault((MasterShop x) => x.shopType == "music_vocal");
				if (masterShop == null)
				{
					global::UnityEngine.Debug.LogError("not found shop. shop type: music_vocal");
					return;
				}
				SetTransitionTypeAreaShop(MenuScreenType.AnotherVocalShop, masterShop.areaId, masterShop.id);
				Close();
			}
			else
			{
				global::UnityEngine.Debug.LogError("not found shop. shop type: music_vocal");
			}
		}
	}
}
