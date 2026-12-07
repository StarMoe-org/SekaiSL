using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class OptionDialog : Common1ButtonDialog
	{
		public enum Page
		{
			None = -1,
			CustomScore,
			Live,
			Volume,
			System,
			Communication
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _tabGroup;

		[global::UnityEngine.SerializeField]
		private OptionCustomScoreSetting _customScoreSetting;

		

		[global::UnityEngine.SerializeField]
		private OptionVolumeSetting _volumeSetting;

		[global::UnityEngine.SerializeField]
		private OptionSystemSetting _systemSetting;

		[global::UnityEngine.SerializeField]
		private OptionCommunicationSetting _communicationSetting;

		private Page _currentPage = Page.Live;

		private LiveSettingData _liveSettingData;

		private ApplicationLocalSettings _applicationLocalSettings;

		private bool _canAssetSetting;

		private bool _canBlockListSetting;

		private bool _showCustomScoreTab;

		private readonly global::System.Collections.Generic.List<int> _activeTabIndices = new global::System.Collections.Generic.List<int>();

		public void Setup(int tabIndex = 0, bool canAssetSetting = false, bool canBlockListSetting = false, bool showCustomScoreTab = false, bool showCommunicationTab = true)
		{
			_liveSettingData = LiveSettingData.LoadFromStorage();
			_applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			global::Sekai.UI.CustomIndexToggleGroup tabGroup = _tabGroup;
			_showCustomScoreTab = showCustomScoreTab;
			if (showCustomScoreTab)
			{
				tabGroup.EnableToggle(0);
			}
			else
			{
				tabGroup.DisableToggle(0);
			}
			global::Sekai.UI.CustomIndexToggleGroup tabGroup2 = _tabGroup;
			if (showCommunicationTab)
			{
				tabGroup2.EnableToggle(4);
			}
			else
			{
				tabGroup2.DisableToggle(4);
			}
			_canAssetSetting = canAssetSetting;
			_canBlockListSetting = canBlockListSetting;
			_currentPage = Page.None;
			bool showCustomScoreTab2 = _showCustomScoreTab;
			_tabGroup.OnSelectedIndexChanged = OnSelectedTab;
			_tabGroup.InitializeSelectIndex(((tabIndex | (showCustomScoreTab2 ? 1 : 0)) == 0) ? 1 : tabIndex);
		}

		private void Save()
		{
			if (_customScoreSetting != null)
			{
				_customScoreSetting.UpdateLocalData();
			}
			
			_volumeSetting.UpdateLoacalData();
			_systemSetting.UpdateLoacalData();
			_communicationSetting.UpdateLocalData(_applicationLocalSettings);
			UpdateServerData();
			LiveSettingData.SaveToStorage(_liveSettingData);
			ApplicationLocalSettings.SaveToStorage(_applicationLocalSettings);
			if (OutGameController.Instance != null)
			{
				OutGameController.Instance.LocalSettings = _applicationLocalSettings;
			}
		}

		private void UpdateServerData()
		{
			bool flag = _systemSetting.IsDisplayLoginStatus();
			
			UserConfig userConfig = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserConfig;
			if (userConfig.isDisplayLoginStatus == flag)
			{
				
			}
			else
			{
				
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected override void OnClickOK()
		{
			Save();
			if (OutGameController.Instance != null)
			{
				global::CP.SystemUtility.SafeCallback(OutGameController.Instance.OnApplyOption);
			}
			base.OnClickOK();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			base.Close();
			DialogBase activeDialog = ScreenManager.Instance.GetActiveDialog("LiveNoteSettingDialog(Clone)");
			if (activeDialog != null)
			{
				activeDialog.Close();
			}
		}

		public void OnSelectedTab(int index)
		{
			if (_currentPage != (Page)index)
			{
				DeactivateCurrentPage();
				_currentPage = (Page)index;
				ActivateCurrentPage();
				UpdateTabLines();
			}
		}

		private void UpdateTabLines()
		{
			global::Sekai.UI.CustomIndexToggleGroup tabGroup = _tabGroup;
			global::System.Collections.Generic.List<int> activeTabIndices = _activeTabIndices;
			if (activeTabIndices == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> indexToggles = tabGroup.IndexToggles;
			activeTabIndices.Clear();
			if (indexToggles.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (indexToggles[num].gameObject.activeSelf)
					{
						_activeTabIndices.Add(num);
					}
					if (num + 1 >= indexToggles.Count)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<int> activeTabIndices2 = _activeTabIndices;
			int count = activeTabIndices2.Count;
			if (count == 0)
			{
				return;
			}
			int num2;
			if (count >= 1)
			{
				num2 = 0;
				while (true)
				{
					UIPartsDialogTab component = indexToggles[activeTabIndices2[num2]].GetComponent<UIPartsDialogTab>();
					if (component != null && component.IsOn)
					{
						activeTabIndices2 = _activeTabIndices;
						break;
					}
					activeTabIndices2 = _activeTabIndices;
					if (num2 + 1 < activeTabIndices2.Count)
					{
						num2++;
						continue;
					}
					num2 = -1;
					break;
				}
			}
			else
			{
				num2 = -1;
			}
			int num3 = 0;
			while (true)
			{
				if (num3 >= activeTabIndices2.Count)
				{
					return;
				}
				UIPartsDialogTab component2 = indexToggles[activeTabIndices2[num3]].GetComponent<UIPartsDialogTab>();
				if (!(component2 == null))
				{
					global::System.Collections.Generic.List<int> activeTabIndices3 = _activeTabIndices;
					if (activeTabIndices3 == null)
					{
						break;
					}
					if (0 - num2 + num3 != 0 && 0 - num2 + num3 != -1 && num3 != activeTabIndices3.Count + -1)
					{
						component2.ShowLine();
					}
					else
					{
						component2.HideLine();
					}
				}
				activeTabIndices2 = _activeTabIndices;
				num3++;
			}
			throw new global::System.NullReferenceException();
		}

		private void DeactivateCurrentPage()
		{
			Page currentPage = _currentPage;
			if ((uint)currentPage > 4u)
			{
				return;
			}
			global::UnityEngine.MonoBehaviour monoBehaviour;
			switch (currentPage)
			{
			case Page.Communication:
				monoBehaviour = _communicationSetting;
				break;
			case Page.System:
				_systemSetting.UpdateLoacalData();
				monoBehaviour = _systemSetting;
				break;
			case Page.Volume:
				_volumeSetting.UpdateLoacalData();
				monoBehaviour = _volumeSetting;
				break;
			case Page.Live:
				
				
				break;
			default:
				if (!(_customScoreSetting != null))
				{
					return;
				}
				_customScoreSetting.UpdateLocalData();
				monoBehaviour = _customScoreSetting;
				break;
			}
			
		}

		private void ActivateCurrentPage()
		{
			Page currentPage = _currentPage;
			if ((uint)currentPage <= 4u)
			{
				switch (currentPage)
				{
				case Page.Communication:
					_communicationSetting.gameObject.SetActive(value: true);
					_communicationSetting.OnPushedListManagementButton = OnPushedListManagementButton;
					_communicationSetting.Setup(_applicationLocalSettings, _canBlockListSetting);
					return;
				case Page.System:
					_systemSetting.gameObject.SetActive(value: true);
					_systemSetting.OnTransitionTitle = OnTransitionTitle;
					_systemSetting.Setup(_applicationLocalSettings, _canAssetSetting);
					return;
				case Page.Volume:
					_volumeSetting.gameObject.SetActive(value: true);
					_volumeSetting.Setup(_applicationLocalSettings);
					return;
				case Page.Live:
					
					
					return;
				}
				if (_customScoreSetting != null)
				{
					_customScoreSetting.gameObject.SetActive(value: true);
					_customScoreSetting.Setup();
				}
			}
			else
			{
				object[] array = new object[1];
				object obj = _currentPage;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("このページ番号は存在しません. _currentPage.{0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("このページ番号は存在しません. _currentPage.{0}", array);
				}
			}
		}

		private void OnTransitionTitle()
		{
			Save();
		}

		private void OnPushedListManagementButton()
		{
			Save();
			if (OutGameController.Instance != null)
			{
				global::CP.SystemUtility.SafeCallback(OutGameController.Instance.OnApplyOption);
			}
			Close();
		}
	}
}
