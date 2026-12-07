namespace Sekai.UI
{
	public class UIPartsLeftTabSubList : UIPartsLeftTabListBase
	{
		protected override bool AllowsPublishSelectEvent(UIPartsLeftTabListCellBase.ViewData beforeSelectedData, UIPartsLeftTabListCellBase.ViewData viewData)
		{
			return true;
		}
	}
}
