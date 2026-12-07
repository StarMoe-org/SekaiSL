using System;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsLeftTabList : UIPartsLeftTabListBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform backPanelTransform;

		public float BackPanelSize => backPanelTransform.rect.width;

		public void SetDisplayingSubTab(bool isDisplaying)
		{
			UIPartsLeftTabListCellBase.ViewData[] array = cellDataList;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (num == num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num3].IsDisplayingSubTab = isDisplaying;
				if (num == num2 + 1)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		protected override bool AllowsPublishSelectEvent(UIPartsLeftTabListCellBase.ViewData beforeSelectedData, UIPartsLeftTabListCellBase.ViewData viewData)
		{
			if (viewData.HasSubData)
			{
				return true;
			}
			return !viewData.Equals(beforeSelectedData);
		}
	}
}
