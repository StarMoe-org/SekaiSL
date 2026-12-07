using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai.Scripts.UI.Dialog
{
	public class PrivateRoomTotalPowerSettingDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _totalPowerMaxInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _totalPowerMinInputField;

		private int? _inputTotalPowerMax;

		private int? _inputTotalPowerMin;

		private int _TotalPowerLowerMin;

		private int _TotalPowerLowerMax;

		private int _TotalPowerUpperMin;

		private int _TotalPowerUpperMax;

		public void Setup(int? totalPowerMax, int? totalPowerMin, global::System.Action<int?, int?> onDecide)
		{
			_TotalPowerLowerMin = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("multi_live_deck_total_power_lower_min");
			_TotalPowerLowerMax = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("multi_live_deck_total_power_lower_max");
			_TotalPowerUpperMin = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("multi_live_deck_total_power_upper_min");
			_TotalPowerUpperMax = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("multi_live_deck_total_power_upper_max");
			SetupTotalPowerMaxInputField(totalPowerMax, totalPowerMin);
			onClickOK = () =>
			{
				PrivateRoomTotalPowerSettingDialog privateRoomTotalPowerSettingDialog = this;
				if (((int?)privateRoomTotalPowerSettingDialog._inputTotalPowerMin).HasValue && ((int?)privateRoomTotalPowerSettingDialog._inputTotalPowerMax).HasValue)
				{
					int value = privateRoomTotalPowerSettingDialog._inputTotalPowerMin.Value;
					PrivateRoomTotalPowerSettingDialog privateRoomTotalPowerSettingDialog2 = this;
					if (privateRoomTotalPowerSettingDialog2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (value > privateRoomTotalPowerSettingDialog2._inputTotalPowerMax.Value)
					{
						global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_TOTAL_POWER_SETTING_ERROR"));
						return;
					}
				}
				global::System.Action<int?, int?> action = onDecide;
				if (action != null)
				{
					PrivateRoomTotalPowerSettingDialog privateRoomTotalPowerSettingDialog3 = this;
					action(privateRoomTotalPowerSettingDialog3._inputTotalPowerMax, privateRoomTotalPowerSettingDialog3._inputTotalPowerMin);
				}
				Close();
			};
		}

		private void SetupTotalPowerMaxInputField(int? totalPowerMax = null, int? totalPowerMin = null)
		{
			if (totalPowerMax.HasValue)
			{
				int value = ((int?)totalPowerMax).Value;
				int totalPowerUpperMax = _TotalPowerUpperMax;
				int totalPowerUpperMin = _TotalPowerUpperMin;
				int? inputTotalPowerMax = null;
				inputTotalPowerMax = ((value < totalPowerUpperMin) ? totalPowerUpperMin : ((value <= totalPowerUpperMax) ? value : totalPowerUpperMax));
				_inputTotalPowerMax = inputTotalPowerMax;
				_totalPowerMaxInputField.text = _inputTotalPowerMax.Value.ToString();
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

		protected override void OnClickOK()
		{
			global::CP.SystemUtility.SafeCallback(onClickOK);
		}
	}
}
