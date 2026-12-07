using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;

using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai.Dialog
{
	public class CustomRoomRuleSettingDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _totalPowerMaxInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _totalPowerMinInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _scoreSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _musicSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _scoreSelectToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _playerInfoSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox[] _selectDifficultyCheckBoxes;

		private int? _inputTotalPowerMax;

		private int? _inputTotalPowerMin;

		private int _TotalPowerLowerMin;

		private int _TotalPowerLowerMax;

		private int _TotalPowerUpperMin;

		private int _TotalPowerUpperMax;

		private global::Sekai.ScoreCalculateType _scoreCalculateType;

		private global::Sekai.MusicSelectionType _musicSelectionType;

		private bool _isDisplayPlayerInfo = true;

		

		

		

		

		private void SetupTotalPowerMaxInputField(int? totalPowerMax = null, int? totalPowerMin = null)
		{
			if (totalPowerMax.HasValue)
			{
				int value = ((int?)totalPowerMax).Value;
				int totalPowerUpperMax = _TotalPowerUpperMax;
				int totalPowerUpperMin = _TotalPowerUpperMin;
				int? inputTotalPowerMax = null;
				inputTotalPowerMax = ((value < totalPowerUpperMin) ? totalPowerUpperMin : ((value <= totalPowerUpperMax) ? value : totalPowerUpperMax));
				global::Sekai.UI.CustomInputFieldTextMesh totalPowerMaxInputField = _totalPowerMaxInputField;
				_inputTotalPowerMax = inputTotalPowerMax;
				totalPowerMaxInputField.text = _inputTotalPowerMax.Value.ToString();
			}
			else
			{
				_inputTotalPowerMax = null;
				_totalPowerMaxInputField.text = global::Sekai.WordingManager.Get("WORD_TOTAL_POWER_NO_UPPER_LIMIT");
			}
			global::Sekai.UI.CustomInputFieldTextMesh totalPowerMinInputField;
			string text;
			if (totalPowerMin.HasValue)
			{
				int value2 = ((int?)totalPowerMin).Value;
				int totalPowerLowerMax = _TotalPowerLowerMax;
				int totalPowerLowerMin = _TotalPowerLowerMin;
				int? inputTotalPowerMin = null;
				inputTotalPowerMin = ((value2 < totalPowerLowerMin) ? totalPowerLowerMin : ((value2 <= totalPowerLowerMax) ? value2 : totalPowerLowerMax));
				totalPowerMinInputField = _totalPowerMinInputField;
				_inputTotalPowerMin = inputTotalPowerMin;
				text = _inputTotalPowerMin.Value.ToString();
			}
			else
			{
				_inputTotalPowerMin = null;
				totalPowerMinInputField = _totalPowerMinInputField;
				text = global::Sekai.WordingManager.Get("WORD_TOTAL_POWER_NO_LOWER_LIMIT");
			}
			totalPowerMinInputField.text = text;
			_totalPowerMaxInputField.onEndEdit.RemoveAllListeners();
			_totalPowerMinInputField.onEndEdit.RemoveAllListeners();
			_totalPowerMaxInputField.onEndEdit.AddListener(OnEndEditTotalPowerMax);
			_totalPowerMinInputField.onEndEdit.AddListener(OnEndEditTotalPowerMin);
			_totalPowerMaxInputField.contentType = global::TMPro.TMP_InputField.ContentType.IntegerNumber;
			_totalPowerMinInputField.contentType = global::TMPro.TMP_InputField.ContentType.IntegerNumber;
			_totalPowerMaxInputField.characterLimit = _TotalPowerUpperMax.ToString().Length;
			_totalPowerMinInputField.characterLimit = _TotalPowerLowerMax.ToString().Length;
		}

		private void SetupDifficultyCheckBox()
		{
			_selectDifficultyCheckBoxes.ForEach((global::Sekai.UIPartsCheckBox x) =>
			{
				x.Check = true;
			});
		}

		private global::Sekai.MusicDifficulty[] GetSelectedDifficulties()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicDifficulty> list = new global::System.Collections.Generic.List<global::Sekai.MusicDifficulty>();
			global::Sekai.UIPartsCheckBox[] selectDifficultyCheckBoxes = _selectDifficultyCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < selectDifficultyCheckBoxes.Length)
			{
				if (selectDifficultyCheckBoxes[(nint)num2].Check)
				{
					list.Add((global::Sekai.MusicDifficulty)(num + 1));
					selectDifficultyCheckBoxes = _selectDifficultyCheckBoxes;
					num2 = (uint)(num + 1);
					num++;
				}
				else
				{
					num2 = (uint)(num + 1);
					num++;
				}
			}
			return list.ToArray();
		}

		private void OnEndEditTotalPowerMax(string input)
		{
			global::Sekai.UI.CustomInputFieldTextMesh totalPowerMaxInputField;
			string text;
			if (int.TryParse(input, out var result))
			{
				int totalPowerUpperMax = _TotalPowerUpperMax;
				int totalPowerUpperMin = _TotalPowerUpperMin;
				int? inputTotalPowerMax = null;
				inputTotalPowerMax = ((result < totalPowerUpperMin) ? totalPowerUpperMin : ((result <= totalPowerUpperMax) ? result : totalPowerUpperMax));
				totalPowerMaxInputField = _totalPowerMaxInputField;
				_inputTotalPowerMax = inputTotalPowerMax;
				text = ((result < totalPowerUpperMin) ? totalPowerUpperMin : ((result <= totalPowerUpperMax) ? result : totalPowerUpperMax)).ToString();
			}
			else if (input.IsNullOrEmpty())
			{
				totalPowerMaxInputField = _totalPowerMaxInputField;
				_inputTotalPowerMax = null;
				text = global::Sekai.WordingManager.Get("WORD_TOTAL_POWER_NO_UPPER_LIMIT");
			}
			else
			{
				bool hasValue = ((int?)_inputTotalPowerMax).HasValue;
				totalPowerMaxInputField = _totalPowerMaxInputField;
				text = (hasValue ? _inputTotalPowerMax.Value.ToString() : global::Sekai.WordingManager.Get("WORD_TOTAL_POWER_NO_UPPER_LIMIT"));
			}
			totalPowerMaxInputField.text = text;
		}

		private void OnEndEditTotalPowerMin(string input)
		{
			global::Sekai.UI.CustomInputFieldTextMesh totalPowerMinInputField;
			string text;
			if (int.TryParse(input, out var result))
			{
				int totalPowerLowerMax = _TotalPowerLowerMax;
				int totalPowerLowerMin = _TotalPowerLowerMin;
				int? inputTotalPowerMin = null;
				inputTotalPowerMin = ((result < totalPowerLowerMin) ? totalPowerLowerMin : ((result <= totalPowerLowerMax) ? result : totalPowerLowerMax));
				totalPowerMinInputField = _totalPowerMinInputField;
				_inputTotalPowerMin = inputTotalPowerMin;
				text = ((result < totalPowerLowerMin) ? totalPowerLowerMin : ((result <= totalPowerLowerMax) ? result : totalPowerLowerMax)).ToString();
			}
			else if (input.IsNullOrEmpty())
			{
				totalPowerMinInputField = _totalPowerMinInputField;
				_inputTotalPowerMin = null;
				text = global::Sekai.WordingManager.Get("WORD_TOTAL_POWER_NO_LOWER_LIMIT");
			}
			else
			{
				bool hasValue = ((int?)_inputTotalPowerMin).HasValue;
				totalPowerMinInputField = _totalPowerMinInputField;
				text = (hasValue ? _inputTotalPowerMin.Value.ToString() : global::Sekai.WordingManager.Get("WORD_TOTAL_POWER_NO_LOWER_LIMIT"));
			}
			totalPowerMinInputField.text = text;
		}

		private void OnScoreTypeIndexChanged(int index)
		{
			_scoreCalculateType = (global::Sekai.ScoreCalculateType)index;
		}

		private void OnScoreSelectTypeIndexChanged(int index)
		{
			
		}

		private void OnMusicSettingIndexChanged(int index)
		{
			_musicSelectionType = (global::Sekai.MusicSelectionType)index;
		}

		private void OnPlayerInfoSettingIndexChanged(int index)
		{
			_isDisplayPlayerInfo = index == 0;
		}

		protected override void OnClickOK()
		{
			global::CP.SystemUtility.SafeCallback(onClickOK);
		}
	}
}
