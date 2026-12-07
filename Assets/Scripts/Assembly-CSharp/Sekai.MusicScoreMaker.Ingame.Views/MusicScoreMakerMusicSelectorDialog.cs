using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMakerMusicSelectorDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("musicDropdown")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _musicDropdown;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("difficultyDropdown")]
		private global::Sekai.UI.CustomDropdown _difficultyDropdown;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("vocalDropdown")]
		private global::Sekai.UI.CustomDropdown _vocalDropdown;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectScoreButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectAcbButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _fillerTimeInputField;

		private global::System.Collections.Generic.List<global::Sekai.MasterMusicAll> _musicList;

		public float FillerSec
		{
			get
			{
				float result;
				return (!float.TryParse(_fillerTimeInputField.text, out result)) ? 0f : result;
			}
		}

		public void Setup(int modelMusicId, string modelDifficulty, int modelVocalId)
		{
			_musicList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap().Values.OrderByDescending((global::Sekai.MasterMusicAll i) => i.id).ToList();
			_musicDropdown.options = _musicList.Select((global::Sekai.MasterMusicAll m) => new global::TMPro.TMP_Dropdown.OptionData($"{m.music.id:0000}:{m.music.title}")).ToList();
			_musicDropdown.onValueChanged.AddListener(OnChangeMusic);
			_musicDropdown.value = _musicList.FindIndex((global::Sekai.MasterMusicAll m) => m.music.id == modelMusicId);
			int num = modelVocalId;
			global::Sekai.UI.CustomDropdown vocalDropdown = _vocalDropdown;
			vocalDropdown.value = (((uint)num >> 31 << 31 == 0) ? vocalDropdown.options.FindIndex((global::TMPro.TMP_Dropdown.OptionData o) =>
			{
				MusicScoreMakerMusicSelectorDialog musicScoreMakerMusicSelectorDialog = this;
				global::Sekai.UI.CustomDropdown musicDropdown = musicScoreMakerMusicSelectorDialog._musicDropdown;
				global::Sekai.MasterMusicVocal masterMusicVocal = musicScoreMakerMusicSelectorDialog._musicList[musicDropdown.value].musicVocals.FirstOrDefault((global::Sekai.MasterMusicVocal v) => v.id == modelVocalId);
				string text = o.text;
				string text2;
				string text3;
				if (masterMusicVocal != null)
				{
					text2 = masterMusicVocal.assetbundleName;
					text3 = masterMusicVocal.caption;
				}
				else
				{
					text2 = null;
					text3 = null;
				}
				return text.StartsWith(text2 + ":" + text3);
			}) : 0);
			global::Sekai.UI.CustomDropdown difficultyDropdown = _difficultyDropdown;
			difficultyDropdown.value = difficultyDropdown.options.FindIndex((global::TMPro.TMP_Dropdown.OptionData o) =>
			{
				string text = modelDifficulty;
				return o.text == text.ToUpper();
			});
			SwitchUIVisibility(value: false);
		}

		private void SwitchUIVisibility(bool value)
		{
			_musicDropdown.transform.parent.gameObject.SetActive(!value);
			_difficultyDropdown.transform.parent.gameObject.SetActive(!value);
			_vocalDropdown.transform.parent.gameObject.SetActive(!value);
			_selectScoreButton.gameObject.SetActive(value);
			_selectAcbButton.gameObject.SetActive(value);
			_fillerTimeInputField.gameObject.SetActive(value);
		}

		private void OnChangeMusic(int musicIndex)
		{
			global::Sekai.UI.CustomDropdown vocalDropdown = _vocalDropdown;
			OnChangeMusic(musicIndex, vocalDropdown.value, _difficultyDropdown.value);
		}

		private void OnChangeMusic(int musicIndex, int selectedVocalValue, int selectedDifficultyValue)
		{
			global::Sekai.MasterMusicAll masterMusicAll = _musicList[musicIndex];
			_vocalDropdown.options = masterMusicAll.musicVocals.Select((global::Sekai.MasterMusicVocal v) => new global::TMPro.TMP_Dropdown.OptionData(v.assetbundleName + ":" + v.caption)).ToList();
			global::Sekai.UI.CustomDropdown vocalDropdown = _vocalDropdown;
			vocalDropdown.value = (((uint)selectedVocalValue >> 31 << 31 == 0) ? ((vocalDropdown.options.Count > selectedVocalValue) ? selectedVocalValue : 0) : 0);
			_difficultyDropdown.options = masterMusicAll.musicDifficulties.Select((global::Sekai.MasterMusicDifficulty d) => new global::TMPro.TMP_Dropdown.OptionData(d.musicDifficulty.ToUpper())).ToList();
			global::Sekai.UI.CustomDropdown difficultyDropdown = _difficultyDropdown;
			difficultyDropdown.value = (((uint)selectedDifficultyValue >> 31 << 31 == 0) ? ((difficultyDropdown.options.Count > selectedDifficultyValue) ? selectedDifficultyValue : 0) : 0);
		}

		public int GetSelectedMusicId()
		{
			int value = _musicDropdown.value;
			if ((uint)value >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterMusicAll> musicList = _musicList;
				if (value >= musicList.Count)
				{
					global::UnityEngine.Debug.LogError("Invalid music selection.");
					return 0;
				}
				return musicList[value].music.id;
			}
			global::UnityEngine.Debug.LogError("Invalid music selection.");
			return 0;
		}

		public string GetSelectedDifficulty()
		{
			global::Sekai.UI.CustomDropdown difficultyDropdown = _difficultyDropdown;
			int value = difficultyDropdown.value;
			if ((uint)value >> 31 << 31 == 0)
			{
				if (value >= difficultyDropdown.options.Count)
				{
					global::UnityEngine.Debug.LogError("Invalid difficulty selection.");
					return string.Empty;
				}
				return _difficultyDropdown.options[_difficultyDropdown.value].text;
			}
			global::UnityEngine.Debug.LogError("Invalid difficulty selection.");
			return string.Empty;
		}

		public int GetSelectedVocalId()
		{
			int value = _musicDropdown.value;
			if ((uint)value >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterMusicAll> musicList = _musicList;
				if (value >= musicList.Count)
				{
					global::UnityEngine.Debug.LogError("Invalid music selection.");
					return 0;
				}
				global::Sekai.MasterMusicAll masterMusicAll = musicList[value];
				string selectedVocal = _vocalDropdown.options[_vocalDropdown.value].text;
				return masterMusicAll.musicVocals.FirstOrDefault((global::Sekai.MasterMusicVocal v) => v.assetbundleName + ":" + v.caption == selectedVocal)?.id ?? 0;
			}
			global::UnityEngine.Debug.LogError("Invalid music selection.");
			return 0;
		}
	}
}
