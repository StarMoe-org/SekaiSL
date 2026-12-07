namespace Sekai.AnotherCutIn
{
	public sealed class MultiLiveAnotherCutInCollectResultCollection
	{
		public readonly AnotherCutInCollectResult[] Results;

		public MultiLiveAnotherCutInCollectResultCollection(AnotherCutInCollectResult[] results)
		{
			Results = results;
		}

		public AnotherCutInCollectResult GetResult(int formationIndex)
		{
			return Results[formationIndex];
		}
	}
}
