using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CommonButtonContent : global::UnityEngine.MonoBehaviour
	{
		public class EnableButtonInfo
		{
			public bool EnableRandomButton { get; }

			public bool EnableChangeVocalButton { get; }

			public bool EnableSettingButton { get; }

			public bool ShouldShowRandomButton { get; }

			public EnableButtonInfo(bool enableRandom, bool enableChangeVocal, bool enableSetting, bool shouldShowRandomButton = false)
			{
				EnableRandomButton = enableRandom;
				EnableChangeVocalButton = enableChangeVocal;
				EnableSettingButton = enableSetting;
				ShouldShowRandomButton = shouldShowRandomButton;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton randomButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton changeVocalButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton settingButton;

		public global::System.Action OnClickRandom;

		public global::System.Action OnClickChangeVocal;

		public global::System.Action OnClickSetting;

		public void Setup(EnableButtonInfo enableButtonInfo)
		{
			ResisterEvent();
			SetupButton(enableButtonInfo);
		}

		private void SetupButton(EnableButtonInfo enableButtonInfo)
		{
			randomButton.SetActive(enableButtonInfo.ShouldShowRandomButton);
			randomButton.enabled = enableButtonInfo.EnableRandomButton;
			changeVocalButton.enabled = enableButtonInfo.EnableChangeVocalButton;
			settingButton.SetActive(enableButtonInfo.EnableSettingButton);
		}

		public void SetupEmpty()
		{
			randomButton.enabled = false;
			changeVocalButton.enabled = false;
		}

		private void ResisterEvent()
		{
			randomButton.RemoveAllAndAddListener(() =>
			{
				OnClickRandom?.Invoke();
			});
			changeVocalButton.RemoveAllAndAddListener(() =>
			{
				OnClickChangeVocal?.Invoke();
			});
			settingButton.RemoveAllAndAddListener(() =>
			{
				OnClickSetting?.Invoke();
			});
		}

		private void SetEnableChangeVocalButton(bool enableChangeVocal)
		{
			changeVocalButton.enabled = enableChangeVocal;
		}
	}
}
