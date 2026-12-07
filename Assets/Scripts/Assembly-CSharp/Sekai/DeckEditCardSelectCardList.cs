using System.Collections.Generic;
using Sekai.UI;

namespace Sekai
{
	public class DeckEditCardSelectCardList : CardList
	{
		protected override global::System.Collections.Generic.List<global::Sekai.CardList.CellData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> sortList)
		{
			global::System.Collections.Generic.List<global::Sekai.CardList.CellData> list = sortList.FindAll((CellData x) => (x.ViewData as global::Sekai.UI.CardListCell.ViewData).Type != global::Sekai.UI.CardListCell.ViewData.EditType.Nothing);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					bool flag = sortList.Remove(list[num]);
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.CardList.CellData> list2;
			switch (sortOrderBy)
			{
			default:
				list2 = sortList;
				break;
			case SortOrderBy.Asc:
				list2 = GetSortListOrderBy(sortList);
				list = GetSortListOrderBy(list);
				break;
			case SortOrderBy.Desc:
				list2 = GetSortListOrderByDescending(sortList);
				list = GetSortListOrderByDescending(list);
				break;
			}
			list2.InsertRange(0, list);
			return list2;
		}
	}
}
