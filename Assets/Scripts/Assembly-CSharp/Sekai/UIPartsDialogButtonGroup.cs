using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.HorizontalLayoutGroup))]
	public sealed class UIPartsDialogButtonGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup layoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton buttonPrefab;

		public void Setup(int buttonCount)
		{
			int childCount = transform.childCount;
			if (childCount + -1 >= 0)
			{
				int num = childCount + -1;
				while (true)
				{
					global::UnityEngine.Object.DestroyImmediate(transform.GetChild(num).gameObject);
					if (num + -1 < 0)
					{
						break;
					}
					num += -1;
				}
			}
			if (buttonCount < 1)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UI.UIPartsCommonButton> list = new global::System.Collections.Generic.List<global::Sekai.UI.UIPartsCommonButton>();
			int num2 = buttonCount;
			while (true)
			{
				list.Add(global::UnityEngine.Object.Instantiate(buttonPrefab, transform));
				if (num2 == 1)
				{
					break;
				}
				num2 += -1;
			}
			if (buttonCount == 3)
			{
				list.ForEach((global::Sekai.UI.UIPartsCommonButton x) =>
				{
					x.SetSize(global::Sekai.UI.UIPartsCommonButton.SizeEnum.M);
				});
			}
			if (buttonCount < 4)
			{
				list.ForEach((global::Sekai.UI.UIPartsCommonButton x) =>
				{
					x.SetSize(global::Sekai.UI.UIPartsCommonButton.SizeEnum.L);
				});
				if (buttonCount >= 2)
				{
					list.Last().SetPrimary();
				}
			}
			else
			{
				list.ForEach((global::Sekai.UI.UIPartsCommonButton x) =>
				{
					x.SetSize(global::Sekai.UI.UIPartsCommonButton.SizeEnum.S);
				});
				list.Last().SetPrimary();
			}
		}

		public void SetButtonSize(global::Sekai.UI.UIPartsCommonButton.SizeEnum size)
		{
			global::Sekai.UI.UIPartsCommonButton[] componentsInChildren = layoutGroup.GetComponentsInChildren<global::Sekai.UI.UIPartsCommonButton>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].SetSize(size);
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
