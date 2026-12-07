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

		private bool _isMidStartMvForced;

		private global::Sekai.LiveSettingData.LiveModeType _savedLiveModeTypeBeforeForce;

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
					if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.TryGetTestPlayLiveModeType(out var liveModeType))
					{
						_liveModeButton.SelectLiveMode(liveModeType);
					}
				}
			}
			if (_enableSetStartMusicTimeMsToggle != null && _liveModeButton != null)
			{
				_enableSetStartMusicTimeMsToggle.onValueChanged.RemoveListener(OnMidStartToggleChanged);
				_enableSetStartMusicTimeMsToggle.onValueChanged.AddListener(OnMidStartToggleChanged);
				if (_enableSetStartMusicTimeMsToggle.isOn)
				{
					ForceToLowMvMode();
					return;
				}
				global::Sekai.LiveModeButton liveModeButton = _liveModeButton;
				_isMidStartMvForced = false;
				liveModeButton.RefreshChangeButtonEnabled();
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

		private void OnMidStartToggleChanged(bool isOn)
		{
			if (isOn)
			{
				ForceToLowMvMode();
			}
			else
			{
				RestoreMvMode();
			}
		}

		private void ForceToLowMvMode()
		{
			if (!_isMidStartMvForced)
			{
				global::Sekai.LiveSettingData.LiveModeType savedLiveModeTypeBeforeForce = _liveModeButton.Get();
				global::Sekai.LiveModeButton liveModeButton = _liveModeButton;
				_savedLiveModeTypeBeforeForce = savedLiveModeTypeBeforeForce;
				_isMidStartMvForced = true;
				liveModeButton.SelectLiveMode(global::Sekai.LiveSettingData.LiveModeType.Low);
				_liveModeButton.SetChangeButtonEnabled(enabled: false);
			}
		}

		private void RestoreMvMode()
		{
			global::Sekai.LiveModeButton liveModeButton = _liveModeButton;
			_isMidStartMvForced = false;
			liveModeButton.SelectLiveMode(_savedLiveModeTypeBeforeForce);
			_liveModeButton.RefreshChangeButtonEnabled();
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
			if (_liveModeButton != null)
			{
				if (_isMidStartMvForced)
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData();
					return;
				}
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetTestPlayLiveModeType(_liveModeButton.Get());
			}
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData();
		}
	}
}
