using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Menu.Transition;
using UnityEngine;

namespace Sekai
{
	public class MenuDialog : SubWindowDialog
	{
		[global::System.SerializableAttribute]
		private class CellInfo
		{
			[global::UnityEngine.SerializeField]
			private MenuSettingData.MenuTransitionType transitionType;

			[global::UnityEngine.SerializeField]
			private MenuDialogCell cell;

			public MenuSettingData.MenuTransitionType TransitionType => transitionType;

			public void Setup(MenuSettingData.Setting setting, global::System.Action<global::Sekai.MenuSettingData.Setting> onMenuTransition)
			{
				cell.Setup(setting, onMenuTransition);
			}
		}

		[global::UnityEngine.SerializeField]
		private CellInfo[] cellInfos;

		public void Setup()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, global::Sekai.MenuSettingData.Setting> dictionary = new MenuSettingData().Initialize();
			CellInfo[] array = cellInfos;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				CellInfo cellInfo = array[(nint)num];
				cellInfo.Setup(dictionary[cellInfo.TransitionType], (MenuSettingData.Setting menuSettingData) =>
				{
					OnMenuTransitionCallBack(menuSettingData).Forget();
				});
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnMenuTransitionCallBack(MenuSettingData.Setting setting)
		{
			global::Sekai.Menu.Transition.Common common = new global::Sekai.Menu.Transition.Common();
			await common.Transtion(argument: setting.ArgumentData, ownerObject: this, type: setting.Type);
			Close();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_SUBWINDOW_CLOSE");
			base.Close();
		}
	}
}
