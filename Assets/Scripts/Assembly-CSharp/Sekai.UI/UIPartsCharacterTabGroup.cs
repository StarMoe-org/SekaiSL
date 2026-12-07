namespace Sekai.UI
{
	public class UIPartsCharacterTabGroup : UIPartsFlexibleTabGroup<global::Sekai.UIPartsCharacterSelectorCell.ViewData>
	{
		public int? GetCurrentCharacterId()
		{
			return GetCurrentCell()?.GetViewData()?.CharacterId;
		}
	}
}
