using System.Collections.Generic;
using System.Linq;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomIndexToggleGroup))]
	public sealed class UIPartsDialogTabGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsDialogTab tabPrefab;

		private readonly global::System.Collections.Generic.List<global::Sekai.UIPartsDialogTab> tabList = new global::System.Collections.Generic.List<global::Sekai.UIPartsDialogTab>();

		public global::Sekai.UI.CustomIndexToggleGroup ToggleGroup => toggleGroup;

		public void Setup()
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsDialogTab> list = tabList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = tabList;
			}
			list.AddRange(toggleGroup.IndexToggles.Select((global::Sekai.UI.CustomToggle x) => x.GetComponent<UIPartsDialogTab>()));
			tabList.ForEach((UIPartsDialogTab x) =>
			{
				x.Setup(OnTabSelectedChanged);
			});
			SetupTab();
		}

		private void OnTabSelectedChanged()
		{
			SetupTab();
		}

		private void SetupTab()
		{
			int num = tabList.FindIndex((UIPartsDialogTab x) => x.IsOn);
			int num2 = tabList.FindLastIndex((UIPartsDialogTab x) => x.gameObject.activeSelf);
			global::System.Collections.Generic.List<global::Sekai.UIPartsDialogTab> list = tabList;
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				UIPartsDialogTab uIPartsDialogTab = list[num3];
				if (num2 != num3 && 0 - num + num3 != 0 && 0 - num + num3 != -1)
				{
					uIPartsDialogTab.ShowLine();
				}
				else
				{
					uIPartsDialogTab.HideLine();
				}
				list = tabList;
			}
		}

		public void Setup(int tabCount)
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
			if (tabCount < 1)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UIPartsDialogTab> list = new global::System.Collections.Generic.List<global::Sekai.UIPartsDialogTab>();
			int num2 = tabCount;
			while (true)
			{
				UIPartsDialogTab uIPartsDialogTab = global::UnityEngine.Object.Instantiate(tabPrefab, transform);
				uIPartsDialogTab.IsOn = false;
				list.Add(uIPartsDialogTab);
				if (num2 == 1)
				{
					break;
				}
				num2 += -1;
			}
			UIPartsDialogTab uIPartsDialogTab2 = list.FirstOrDefault();
			if (!(uIPartsDialogTab2 == null))
			{
				uIPartsDialogTab2.IsOn = true;
				list.Last().HideLine();
				global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> indexToggles = toggleGroup.IndexToggles;
				int count = indexToggles.Count;
				indexToggles.Clear();
				list.ForEach((UIPartsDialogTab x) =>
				{
					toggleGroup.IndexToggles.Add(x.GetComponent<global::Sekai.UI.CustomToggle>());
				});
			}
		}

		public void ShowBadge(int index, bool isShow)
		{
			tabList[index].IsShowBadge = isShow;
		}
	}
}
