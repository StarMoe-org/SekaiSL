using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class StampLocalSetting
	{
		[global::MessagePack.KeyAttribute("ViewPage")]
		public StampUtility.StampViewPage ViewPage { get; set; }

		[global::MessagePack.KeyAttribute("FilteringCharacterIds")]
		public int[] FilteringCharacterIds { get; set; } = StampUtility.GetAllFilteringIds();

		[global::MessagePack.KeyAttribute("IsOtherChecked")]
		public bool IsOtherChecked { get; set; } = true;

		[global::MessagePack.KeyAttribute("SortMode")]
		public StampUtility.StampSortMode SortMode { get; set; }

		[global::MessagePack.KeyAttribute("SortOrder")]
		public SortOrderBy SortOrder { get; set; }

		public void Set(StampUtility.StampViewPage viewPage, int[] filteringCharacterIds, bool isOtherChecked, StampUtility.StampSortMode sortMode, SortOrderBy sortOrder)
		{
			FilteringCharacterIds = filteringCharacterIds;
			ViewPage = viewPage;
			IsOtherChecked = isOtherChecked;
			SortMode = sortMode;
			SortOrder = sortOrder;
		}
	}
}
