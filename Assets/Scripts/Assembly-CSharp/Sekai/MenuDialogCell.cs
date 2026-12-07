using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MenuDialogCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage badge;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		private global::System.Action<global::Sekai.MenuSettingData.Setting> onMenuTransition;

		private MenuSettingData.Setting menuSetting;

		public void Setup(MenuSettingData.Setting setting, global::System.Action<global::Sekai.MenuSettingData.Setting> onMenuTransition)
		{
			this.onMenuTransition = onMenuTransition;
			menuSetting = setting;
			badge.enabled = setting.IsBadge;
			button.RemoveAllAndAddListener(OnButtonClick);
		}

		private void OnButtonClick()
		{
			onMenuTransition?.Invoke(menuSetting);
		}
	}
}
