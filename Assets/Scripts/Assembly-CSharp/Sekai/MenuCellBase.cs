using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class MenuCellBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage icon;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText text;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage badge;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		public global::System.Action<global::Sekai.MenuSettingData.Setting> OnMenuTransition;

		protected MenuSettingData.Setting menuSetting;

		public void Setup(MenuSettingData.MenuTransitionType type, MenuSettingData.Setting setting, global::System.Action<global::Sekai.MenuSettingData.Setting> onMenuTranstion)
		{
			OnMenuTransition = onMenuTranstion;
			menuSetting = setting;
			icon.SpriteName = setting.IconSpriteName;
			icon.SetNativeSize();
			text.text = WordingManager.Get(setting.Name);
			badge.enabled = setting.IsBadge;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnButtonClick()
		{
			OnMenuTransition?.Invoke(menuSetting);
		}
	}
}
