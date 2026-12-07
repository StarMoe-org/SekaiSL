namespace Sekai
{
	public class BondsUpdateExpResultViewData
	{
		public readonly int BondsGroupId;

		public readonly UpdateExpResult ExpResult;

		public BondsUpdateExpResultViewData(int bondsGroupId, UpdateExpResult expResult)
		{
			ExpResult = expResult;
			BondsGroupId = bondsGroupId;
		}
	}
}
