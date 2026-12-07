using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class CustomSelectableDefine
	{
		private static global::UnityEngine.UI.ColorBlock defaultColors;

		private static global::System.Collections.Generic.Dictionary<global::Sekai.UI.SeType, string> seTable;

		private static global::UnityEngine.UI.Navigation defaultNavigation;

		public static void SetDefalutValue(global::UnityEngine.UI.Selectable selectable)
		{
			global::UnityEngine.UI.Graphic graphic = selectable.targetGraphic;
			if (graphic is null)
			{
				graphic = selectable.GetComponent<global::UnityEngine.UI.Graphic>();
			}
			selectable.targetGraphic = graphic;
			selectable.colors = defaultColors;
			selectable.navigation = defaultNavigation;
			selectable.transition = global::UnityEngine.UI.Selectable.Transition.None;
		}

		public static bool CheckPointerClickAction(global::UnityEngine.UI.Selectable selectable, global::Sekai.InputManager.IntervalUseType interval, SeType se, string OtherSeName = "")
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CheckAndResetIntervalTime(interval);
			if (!flag)
			{
				if (!selectable.IsActive())
				{
					return !flag;
				}
				if (!selectable.IsInteractable())
				{
					return !flag;
				}
				PlaySE(se, OtherSeName);
			}
			return !flag;
		}

		public static void PlaySE(SeType se, string OtherSeName = "")
		{
			string text = seTable[se];
			global::Sekai.SoundManager instance;
			if (string.IsNullOrEmpty(text))
			{
				if (se != SeType.Other)
				{
					return;
				}
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(OtherSeName))
				{
					global::CP.LogUtility.LogError("存在しないキュー名が指定されました " + OtherSeName);
					return;
				}
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				text = OtherSeName;
			}
			else
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			}
			instance.PlaySEOneShot(text);
		}

		static CustomSelectableDefine()
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
			defaultColors.normalColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			defaultColors.highlightedColor = new global::UnityEngine.Color
			{
				r = 245f / 255f,
				g = 245f / 255f,
				b = 245f / 255f,
				a = 1f
			};
			defaultColors.pressedColor = new global::UnityEngine.Color
			{
				r = 200f / 255f,
				g = 200f / 255f,
				b = 200f / 255f,
				a = 1f
			};
			defaultColors.selectedColor = default;
			defaultColors.disabledColor = new global::UnityEngine.Color
			{
				r = 200f / 255f,
				g = 200f / 255f,
				b = 200f / 255f,
				a = 128f / 255f
			};
			defaultColors.colorMultiplier = 1f;
			defaultColors.fadeDuration = 0.1f;
			seTable = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.SeType, string>
			{
				{
					SeType.Decide,
					"SE_DECIDE1"
				},
				{
					SeType.Cancel,
					"SE_CANCEL"
				},
				{
					SeType.MysekaiDecide,
					"se_mysekai_ui_decision"
				},
				{
					SeType.MysekaiSelect,
					"se_mysekai_ui_select"
				},
				{
					SeType.MysekaiCancel,
					"se_mysekai_ui_cancel"
				},
				{
					SeType.Other,
					string.Empty
				},
				{
					SeType.None,
					string.Empty
				}
			};
			defaultNavigation = default;
		}
	}
}
