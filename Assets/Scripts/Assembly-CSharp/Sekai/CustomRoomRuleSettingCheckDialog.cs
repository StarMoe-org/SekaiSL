using System;
using System.Collections.Generic;

using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CustomRoomRuleSettingCheckDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalPowerMax;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalPowerMin;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _scoreSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _musicSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _scoreSelectToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _playerInfoSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] _selectDifficultyCheckBoxes;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] _selectDifficultyCheckBoxCovers;

		

		
	}
}
