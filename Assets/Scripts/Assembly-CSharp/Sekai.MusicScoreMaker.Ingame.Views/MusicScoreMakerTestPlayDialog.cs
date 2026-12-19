using CP;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMakerTestPlayDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _enableSetStartMusicTimeMsToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _autoPlayToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.LiveModeButton _liveModeButton;

		public void Setup(int musicId)
		{
			if (_enableSetStartMusicTimeMsToggle != null)
			{
				_enableSetStartMusicTimeMsToggle.isOn = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled;
				_enableSetStartMusicTimeMsToggle.onValueChanged.RemoveAllListeners();
				_enableSetStartMusicTimeMsToggle.onValueChanged.AddListener((bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled = isOn;
				});
			}
			if (_autoPlayToggle != null)
			{
				_autoPlayToggle.isOn = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoPlayEnabled;
				_autoPlayToggle.onValueChanged.RemoveAllListeners();
				_autoPlayToggle.onValueChanged.AddListener((bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoPlayEnabled = isOn;
				});
			}
			if (_liveModeButton != null)
			{
				global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
				if (masterMusicAll != null)
				{
					_liveModeButton.SetupLiveMode(masterMusicAll, isCheckParameter: true);
					// SekaiSL: always the plain 2D background, as SLLaunch.Play has it (the 3D MVs are cropped; loading one never ends).
					_liveModeButton.SelectLiveMode(global::Sekai.LiveSettingData.LiveModeType.Low);
					_liveModeButton.SetChangeButtonEnabled(enabled: false);
				}
			}
		}

		public global::Sekai.LiveSettingData.LiveModeType GetSelectedLiveModeType()
		{
			if (_liveModeButton != null)
			{
				return _liveModeButton.Get();
			}
			return global::Sekai.LiveSettingData.LiveModeType.Low;
		}

		public global::Sekai.MusicCategory GetSelectedMusicCategory()
		{
			global::Sekai.LiveSettingData.LiveModeType selectedLiveModeType = GetSelectedLiveModeType();
			if ((uint)selectedLiveModeType <= 4u)
			{
				return selectedLiveModeType switch
				{
					global::Sekai.LiveSettingData.LiveModeType.High3D => global::Sekai.MusicCategory.mv, 
					global::Sekai.LiveSettingData.LiveModeType.Default3D => global::Sekai.MusicCategory.mv, 
					global::Sekai.LiveSettingData.LiveModeType.Mode2D => global::Sekai.MusicCategory.mv_2d, 
					global::Sekai.LiveSettingData.LiveModeType.Low => global::Sekai.MusicCategory.none, 
					_ => global::Sekai.MusicCategory.original, 
				};
			}
			return global::Sekai.MusicCategory.none;
		}

		protected override void OnClickOK()
		{
			ApplyData();
			base.OnClickOK();
		}

		private void ApplyData()
		{
			if (_enableSetStartMusicTimeMsToggle != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled = _enableSetStartMusicTimeMsToggle.isOn;
			}
			if (_autoPlayToggle != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoPlayEnabled = _autoPlayToggle.isOn;
			}
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData();
		}
	}
}
