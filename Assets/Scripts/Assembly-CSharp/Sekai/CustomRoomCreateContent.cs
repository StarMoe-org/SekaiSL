using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;




using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai
{
	public class CustomRoomCreateContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _customScroll;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _roomIdText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _copyButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _cancelButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _createButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _totalPowerMaxInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _totalPowerMinInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _scoreSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _scoreSelectToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _musicSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _playerInfoSettingToggleGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] _selectDifficultyCheckBoxes;

		private int privateRoomNumber;

		private ConnectingSubWindowDialog connectingDialog;

		private global::System.Collections.Generic.List<global::Sekai.MasterMultiLiveLobby> roomList;

		

		

		private MasterMultiLiveLobby lobbyMaster;

		private global::System.Action onSuccessReserveRoom;

		private global::System.Action onReserveCancel;

		private global::System.Action onClickCancel;

		private global::System.Action onJoinReservedRoomAction;

		private global::System.Action _onStartCreateRoom;

		

		private int? _inputTotalPowerMax;

		private int? _inputTotalPowerMin;

		private int _TotalPowerLowerMin;

		private int _TotalPowerLowerMax;

		private int _TotalPowerUpperMin;

		private int _TotalPowerUpperMax;

		private ScoreCalculateType _scoreCalculateType;

		private MusicSelectionType _musicSelectionType;

		private bool _isDisplayPlayerInfo;

		

		private bool _initializedDifficultyCheckboxes;

		

		public void ApplyCachedRoomRuleSettings()
		{
			LiveSettingData liveSettingData = LiveSettingData.LoadFromStorage();
			if (liveSettingData == null)
			{
				return;
			}
			int customRoomScoreSettingIndex = liveSettingData.CustomRoomScoreSettingIndex;
			global::Sekai.UI.CustomIndexToggleGroup scoreSettingToggleGroup = _scoreSettingToggleGroup;
			_scoreCalculateType = (ScoreCalculateType)customRoomScoreSettingIndex;
			scoreSettingToggleGroup.SetSelectedIndexWithoutNotify(customRoomScoreSettingIndex);
			bool customRoomIsDisplayPlayerInfo = liveSettingData.CustomRoomIsDisplayPlayerInfo;
			global::Sekai.UI.CustomIndexToggleGroup musicSettingToggleGroup = _musicSettingToggleGroup;
			_isDisplayPlayerInfo = customRoomIsDisplayPlayerInfo;
			musicSettingToggleGroup.SetSelectedIndexWithoutNotify(liveSettingData.CustomRoomSelectedMusicType);
			int customRoomSelectedMusicType = liveSettingData.CustomRoomSelectedMusicType;
			global::Sekai.UI.CustomIndexToggleGroup playerInfoSettingToggleGroup = _playerInfoSettingToggleGroup;
			_musicSelectionType = (MusicSelectionType)customRoomSelectedMusicType;
			playerInfoSettingToggleGroup.SetSelectedIndexWithoutNotify((_isDisplayPlayerInfo ? 1 : 0) ^ 1);
			int scoreSelectType = liveSettingData.ScoreSelectType;
			global::Sekai.UI.CustomIndexToggleGroup scoreSelectToggleGroup = _scoreSelectToggleGroup;
			
			scoreSelectToggleGroup.SetSelectedIndexWithoutNotify(scoreSelectType);
			int[] customRoomSelectedDifficulties = liveSettingData.CustomRoomSelectedDifficulties;
			if (customRoomSelectedDifficulties == null || customRoomSelectedDifficulties.Length == 0)
			{
				return;
			}
			UIPartsCheckBox[] selectDifficultyCheckBoxes = _selectDifficultyCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < selectDifficultyCheckBoxes.Length)
			{
				selectDifficultyCheckBoxes[(nint)num2].Check = false;
				selectDifficultyCheckBoxes = _selectDifficultyCheckBoxes;
				num++;
				num2++;
			}
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>(liveSettingData.CustomRoomSelectedDifficulties);
			UIPartsCheckBox[] selectDifficultyCheckBoxes2 = _selectDifficultyCheckBoxes;
			long num3 = 0L;
			int num4 = 0;
			while (num3 < selectDifficultyCheckBoxes2.Length)
			{
				if (hashSet.Contains(num4 + 1))
				{
					_selectDifficultyCheckBoxes[(nint)num3].Check = true;
				}
				selectDifficultyCheckBoxes2 = _selectDifficultyCheckBoxes;
				num3++;
				num4++;
			}
		}

		

		private void OnCancelConnectDialog()
		{
			
			CloseConnectingDialog();
			onReserveCancel?.Invoke();
		}

		private void CloseConnectingDialog()
		{
			if (connectingDialog != null)
			{
				connectingDialog.Close();
				connectingDialog = null;
			}
		}

		private void SetupTotalPowerMaxInputField()
		{
			LiveSettingData liveSettingData = LiveSettingData.LoadFromStorage();
			if (liveSettingData != null)
			{
				int? customRoomTotalPowerUpperLimit = liveSettingData.CustomRoomTotalPowerUpperLimit;
				global::Sekai.UI.CustomInputFieldTextMesh totalPowerMaxInputField;
				string text;
				if (customRoomTotalPowerUpperLimit.HasValue)
				{
					int value = customRoomTotalPowerUpperLimit.Value;
					int totalPowerUpperMin = _TotalPowerUpperMin;
					int totalPowerUpperMax = _TotalPowerUpperMax;
					int? inputTotalPowerMax = null;
					inputTotalPowerMax = ((value < totalPowerUpperMin) ? totalPowerUpperMin : ((value <= totalPowerUpperMax) ? value : totalPowerUpperMax));
					_inputTotalPowerMax = inputTotalPowerMax;
					totalPowerMaxInputField = _totalPowerMaxInputField;
					text = _inputTotalPowerMax.Value.ToString();
				}
				else
				{
					_inputTotalPowerMax = null;
					totalPowerMaxInputField = _totalPowerMaxInputField;
					text = WordingManager.Get("WORD_TOTAL_POWER_NO_UPPER_LIMIT");
				}
				totalPowerMaxInputField.text = text;
				int? customRoomTotalPowerLowerLimit = liveSettingData.CustomRoomTotalPowerLowerLimit;
				global::Sekai.UI.CustomInputFieldTextMesh totalPowerMinInputField;
				string text2;
				if (customRoomTotalPowerLowerLimit.HasValue)
				{
					int value2 = customRoomTotalPowerLowerLimit.Value;
					int totalPowerLowerMin = _TotalPowerLowerMin;
					int totalPowerLowerMax = _TotalPowerLowerMax;
					int? inputTotalPowerMin = null;
					inputTotalPowerMin = ((value2 < totalPowerLowerMin) ? totalPowerLowerMin : ((value2 <= totalPowerLowerMax) ? value2 : totalPowerLowerMax));
					_inputTotalPowerMin = inputTotalPowerMin;
					totalPowerMinInputField = _totalPowerMinInputField;
					text2 = _inputTotalPowerMin.Value.ToString();
				}
				else
				{
					_inputTotalPowerMin = null;
					totalPowerMinInputField = _totalPowerMinInputField;
					text2 = WordingManager.Get("WORD_TOTAL_POWER_NO_LOWER_LIMIT");
				}
				totalPowerMinInputField.text = text2;
			}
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
			if (!_initializedDifficultyCheckboxes)
			{
				_initializedDifficultyCheckboxes = true;
				_selectDifficultyCheckBoxes.ForEach((UIPartsCheckBox x) =>
				{
					x.Check = true;
				});
			}
		}

		private MusicDifficulty[] GetSelectedDifficulties()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicDifficulty> list = new global::System.Collections.Generic.List<global::Sekai.MusicDifficulty>();
			UIPartsCheckBox[] selectDifficultyCheckBoxes = _selectDifficultyCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < selectDifficultyCheckBoxes.Length)
			{
				if (selectDifficultyCheckBoxes[(nint)num2].Check)
				{
					list.Add((MusicDifficulty)(num + 1));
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

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Open()
		{
		}

		protected void OnClickCreate()
		{
			int num;
			if (((int?)_inputTotalPowerMin).HasValue)
			{
				if (!((int?)_inputTotalPowerMax).HasValue)
				{
					num = 0;
				}
				else
				{
					bool hasValue = ((int?)_inputTotalPowerMin).HasValue;
					int valueOrDefault = ((int?)_inputTotalPowerMin).GetValueOrDefault();
					bool hasValue2 = ((int?)_inputTotalPowerMax).HasValue;
					num = ((valueOrDefault > ((int?)_inputTotalPowerMax).GetValueOrDefault() && hasValue && hasValue2) ? 1 : 0) & 1;
				}
			}
			else
			{
				num = 0;
			}
			int num2 = GetSelectedDifficulties().Length;
			if (num == 0 && num2 != 0)
			{
				
				
				
				if (((int?)_inputTotalPowerMin).HasValue)
				{
					
				}
				else
				{
					
				}
				
				
				
				
				
				
				int? inputTotalPowerMin = _inputTotalPowerMin;
				
				
				ScoreCalculateType scoreCalculateType = _scoreCalculateType;
				MusicSelectionType musicSelectionType = _musicSelectionType;
				
				
				
				
				
				
				ShowConnectingDialog();
				_onStartCreateRoom?.Invoke();
				LiveSettingData liveSettingData = LiveSettingData.LoadFromStorage();
				if (liveSettingData == null)
				{
					return;
				}
				liveSettingData.CustomRoomTotalPowerUpperLimit = _inputTotalPowerMax;
				liveSettingData.CustomRoomTotalPowerLowerLimit = _inputTotalPowerMin;
				liveSettingData.CustomRoomScoreSettingIndex = (int)_scoreCalculateType;
				liveSettingData.CustomRoomIsDisplayPlayerInfo = _isDisplayPlayerInfo;
				liveSettingData.CustomRoomSelectedMusicType = (int)_musicSelectionType;
				
				MusicDifficulty[] selectedDifficulties = GetSelectedDifficulties();
				if (selectedDifficulties != null)
				{
					int num3 = selectedDifficulties.Length;
					if (num3 == 0)
					{
						liveSettingData.CustomRoomSelectedDifficulties = null;
					}
					else
					{
						int[] array = new int[num3];
						int num4 = selectedDifficulties.Length;
						if (num4 >= 1)
						{
							long num5 = 0L;
							while (true)
							{
								if ((uint)num5 >= (uint)num4)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num5 >= (uint)array.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array[(nint)num5] = (int)selectedDifficulties[(nint)num5];
								if (num5 + 1L >= num4)
								{
									break;
								}
								num5++;
							}
							liveSettingData.CustomRoomSelectedDifficulties = array;
						}
						else
						{
							liveSettingData.CustomRoomSelectedDifficulties = array;
						}
					}
				}
				else
				{
					liveSettingData.CustomRoomSelectedDifficulties = null;
				}
				LiveSettingData.SaveToStorage(liveSettingData);
			}
			else
			{
				ChainDialogPlayer chainDialogPlayer = ScreenManager.Instance.CreateChainDialogPlayer();
				if (num != 0)
				{
					SubWindowDialog subWindowDialog = chainDialogPlayer.ChainSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_TOTAL_POWER_SETTING_ERROR"));
				}
				if (num2 == 0)
				{
					SubWindowDialog subWindowDialog2 = chainDialogPlayer.ChainSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_DIFFICULTY_SELECTION_ERROR"));
				}
				chainDialogPlayer.Play(null, null);
			}
		}

		private void ShowConnectingDialog()
		{
			connectingDialog = ConnectingSubWindowDialog.Create(WordingManager.Get("MSG_MATCHING_CREATE_ROOM"));
			connectingDialog.Setup(OnCancelConnectDialog);
		}

		private void OnClickCancel()
		{
			
			
			onClickCancel?.Invoke();
		}

		private void OnJoinRoom()
		{
			CloseConnectingDialog();
			onJoinReservedRoomAction?.Invoke();
			ScoreCalculateType scoreCalculateType = _scoreCalculateType;
			MusicSelectionType musicSelectionType = _musicSelectionType;
			MusicDifficulty[] selectedDifficulties = GetSelectedDifficulties();
			bool isDisplayPlayerInfo = _isDisplayPlayerInfo;
			
			
			
			
		}

		private void OnEndEditTotalPowerMax(string input)
		{
			global::Sekai.UI.CustomInputFieldTextMesh totalPowerMaxInputField;
			string text;
			if (int.TryParse(input, out var result))
			{
				int totalPowerUpperMin = _TotalPowerUpperMin;
				int totalPowerUpperMax = _TotalPowerUpperMax;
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
				text = WordingManager.Get("WORD_TOTAL_POWER_NO_UPPER_LIMIT");
			}
			else
			{
				bool hasValue = ((int?)_inputTotalPowerMax).HasValue;
				totalPowerMaxInputField = _totalPowerMaxInputField;
				text = (hasValue ? _inputTotalPowerMax.Value.ToString() : WordingManager.Get("WORD_TOTAL_POWER_NO_UPPER_LIMIT"));
			}
			totalPowerMaxInputField.text = text;
		}

		private void OnEndEditTotalPowerMin(string input)
		{
			global::Sekai.UI.CustomInputFieldTextMesh totalPowerMinInputField;
			string text;
			if (int.TryParse(input, out var result))
			{
				int totalPowerLowerMin = _TotalPowerLowerMin;
				int totalPowerLowerMax = _TotalPowerLowerMax;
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
				text = WordingManager.Get("WORD_TOTAL_POWER_NO_LOWER_LIMIT");
			}
			else
			{
				bool hasValue = ((int?)_inputTotalPowerMin).HasValue;
				totalPowerMinInputField = _totalPowerMinInputField;
				text = (hasValue ? _inputTotalPowerMin.Value.ToString() : WordingManager.Get("WORD_TOTAL_POWER_NO_LOWER_LIMIT"));
			}
			totalPowerMinInputField.text = text;
		}

		public void OnClickCopy()
		{
			CopyIdSubWindowDialog copyIdSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<CopyIdSubWindowDialog>(string.Empty, null, allowCloseExternal: true, DialogType.CopyIdSubWindowDialog);
			global::UnityEngine.GUIUtility.systemCopyBuffer = _roomIdText.text;
			copyIdSubWindowDialog.Setup(_roomIdText.text);
		}

		private void OnScoreTypeIndexChanged(int index)
		{
			_scoreCalculateType = (ScoreCalculateType)index;
		}

		private void OnScoreSelectTypeIndexChanged(int index)
		{
			
		}

		private void OnMusicSettingIndexChanged(int index)
		{
			_musicSelectionType = (MusicSelectionType)index;
		}

		private void OnPlayerInfoSettingIndexChanged(int index)
		{
			_isDisplayPlayerInfo = index == 0;
		}

		private void OnSuccessReserveRoom()
		{
			if (!global::CP.GameObjectUtility.IsNull(connectingDialog))
			{
				connectingDialog.Close();
			}
			if (!(this == null))
			{
				
				
				onSuccessReserveRoom?.Invoke();
			}
		}

		

		public void Cancel()
		{
			onReserveCancel?.Invoke();
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}
	}
}
