using System;

namespace Sekai.UI
{
	public interface IUIPartsLeftTabList
	{
		global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> OnSelectCell { get; set; }

		void Initialize(UIPartsLeftTabListCellBase.ViewData[] datas, UIPartsLeftTabListCellBase.ViewData selectedViewData);

		void Refresh(bool resetContentPosition);
	}
}
