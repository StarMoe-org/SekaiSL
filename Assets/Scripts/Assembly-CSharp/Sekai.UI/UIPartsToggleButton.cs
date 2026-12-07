using System;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class UIPartsToggleButton : global::Sekai.UIPartsToggleBase
	{
		[global::UnityEngine.SerializeField]
		protected CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic[] graphics;

		[global::UnityEngine.SerializeField]
		private GraphicButtonTapEffect[] tapEffects;

		private global::System.Action<bool> _onToggleChanged;

		public void Setup(global::Sekai.UIPartsToggleBase.State state, global::System.Action<bool> onToggleChanged)
		{
			base.Setup(state);
			_onToggleChanged = onToggleChanged;
			OnToggleOn = () =>
			{
				_onToggleChanged?.Invoke(obj: true);
			};
			OnToggleOff = () =>
			{
				_onToggleChanged?.Invoke(obj: false);
			};
			button.RemoveAllAndAddListener(OnClick);
		}

		protected override void UpdateView(global::Sekai.UIPartsToggleBase.State state)
		{
			button.enabled = state != global::Sekai.UIPartsToggleBase.State.Disable;
			GraphicButtonTapEffect[] array = tapEffects;
			int num = array.Length;
			global::UnityEngine.Color cOLOR_BASE_PK = global::Sekai.ColorUtility.COLOR_BASE_PK;
			global::UnityEngine.Color cOLOR_BASE_DBL = global::Sekai.ColorUtility.COLOR_BASE_DBL;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2].SetDefaultColor((state != global::Sekai.UIPartsToggleBase.State.On) ? cOLOR_BASE_DBL : cOLOR_BASE_PK);
					if (num3 + 1 >= array.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			global::UnityEngine.UI.Graphic[] array2 = graphics;
			if (array2.Length < 1)
			{
				return;
			}
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				array2[(nint)num4].color = ((state != global::Sekai.UIPartsToggleBase.State.On) ? cOLOR_BASE_DBL : cOLOR_BASE_PK);
				if (num5 + 1 >= array2.Length)
				{
					break;
				}
				num4 = (uint)(num5 + 1);
				num5++;
			}
		}

		private void ToggleChanged(bool isOn)
		{
			_onToggleChanged?.Invoke(isOn);
		}
	}
}
