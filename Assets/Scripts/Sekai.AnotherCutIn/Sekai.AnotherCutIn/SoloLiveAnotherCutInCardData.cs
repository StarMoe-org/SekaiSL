namespace Sekai.AnotherCutIn
{
	public class SoloLiveAnotherCutInCardData
	{
		public readonly int CutInSlotIndex;

		public readonly int MasterRank;

		public readonly bool IsAnotherCutIn;

		public SoloLiveAnotherCutInCardData(int cutInSlotIndex, int masterRank)
		{
			CutInSlotIndex = cutInSlotIndex;
			MasterRank = masterRank;
			IsAnotherCutIn = (uint)cutInSlotIndex >> 31 == 0;
		}
	}
}
