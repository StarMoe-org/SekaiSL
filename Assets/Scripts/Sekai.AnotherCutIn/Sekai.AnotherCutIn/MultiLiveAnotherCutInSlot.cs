namespace Sekai.AnotherCutIn
{
	public class MultiLiveAnotherCutInSlot
	{
		public readonly int MasterRank;

		public readonly bool IsAnotherCutIn;

		public MultiLiveAnotherCutInSlot(bool isAnotherCutIn, int masterRank)
		{
			MasterRank = masterRank;
			IsAnotherCutIn = isAnotherCutIn;
		}
	}
}
