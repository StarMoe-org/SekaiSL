namespace Sekai
{
	public class BondExpDialogViewData
	{
		public readonly BondsUpdateExpResultViewData[] BondsUpdateExpResultViewDataList;

		public readonly int LeaderCharacterId;

		public readonly int[] CharacterIds;

		public BondExpDialogViewData(BondsUpdateExpResultViewData[] bondsUpdateExpResultViewDataList, int leaderCharacterId, int[] characterIds)
		{
			BondsUpdateExpResultViewDataList = bondsUpdateExpResultViewDataList;
			CharacterIds = characterIds;
			LeaderCharacterId = leaderCharacterId;
		}
	}
}
