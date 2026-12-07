using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SortFilterSettingData
	{
		[global::MessagePack.KeyAttribute("FilterUnit")]
		public CardList.FilterUnit FilterUnit { get; set; }

		[global::MessagePack.KeyAttribute("FilterAttribute")]
		public CardList.FilterAttribute FilterAttribute { get; set; }

		[global::MessagePack.KeyAttribute("FilterEpisode")]
		public CardList.FilterEpisode FilterEpisode { get; set; }

		[global::MessagePack.KeyAttribute("FilterAnotherCutIn")]
		public CardList.FilterAnotherCutIn FilterAnotherCutIn { get; set; }

		[global::MessagePack.KeyAttribute("UnCheckedFilterRarityTypes")]
		public CardRarityFilterType[] UnCheckedFilterRarityTypes { get; set; }

		[global::MessagePack.KeyAttribute("unCheckedFilterSkillTypes")]
		public SkillFilterType[] unCheckedFilterSkillTypes { get; set; }

		[global::MessagePack.KeyAttribute("FilterCostumeTypes")]
		public CardList.FilterCostumeType[] FilterCostumeTypes { get; set; }

		[global::MessagePack.KeyAttribute("SortKey")]
		public CardList.SortKey SortKey { get; set; }

		[global::MessagePack.KeyAttribute("CheckedCharacterIds")]
		public int[] UnCheckedCharacterIds { get; set; }

		[global::MessagePack.KeyAttribute("SortOrderByAsc")]
		public bool SortOrderByAsc { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public SortOrderBy SortOrderBy => (SortOrderBy)((SortOrderByAsc ? 1 : 0) ^ 1);

		public void SetSortOrderBy(SortOrderBy sortOrderBy)
		{
			switch (sortOrderBy)
			{
			case SortOrderBy.Desc:
				SortOrderByAsc = false;
				break;
			case SortOrderBy.Asc:
				SortOrderByAsc = true;
				break;
			}
		}
	}
}
