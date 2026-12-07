namespace Sekai.UI
{
	public class CardListFilterSortSettingData
	{
		public global::Sekai.CardList.FilterUnit FilterUnit { get; set; }

		public global::Sekai.CardList.FilterAttribute FilterAttribute { get; set; }

		public global::Sekai.CardList.FilterEpisode FilterEpisode { get; set; }

		public global::Sekai.CardList.FilterAnotherCutIn FilterAnotherCutIn { get; set; }

		public global::Sekai.CardRarityFilterType[] UnCheckedFilterRarityTypes { get; set; }

		public global::Sekai.SkillFilterType[] UnCheckedFilterSkillTypes { get; set; }

		public global::Sekai.CardList.FilterCostumeType[] FilterCostumeTypes { get; set; }

		public bool IsUseFilterCostume { get; set; }

		public global::Sekai.CardList.SortKey SortKey { get; set; }

		public int[] UnCheckedCharacterIds { get; set; }
	}
}
