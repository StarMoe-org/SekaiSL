namespace Sekai.AnotherCutIn
{
	public class MultiLiveFormationData
	{
		public readonly int LeaderSlotIndex;

		public readonly MultiLiveAnotherCutInSlot[] Slots;

		public MultiLiveFormationData(int leaderSlotIndex, MultiLiveAnotherCutInSlot[] slots)
		{
			Slots = slots;
			LeaderSlotIndex = leaderSlotIndex;
		}

		public MultiLiveFormationData(int leaderSlotIndex, MultiLiveAnotherCutInSlot slot1, MultiLiveAnotherCutInSlot slot2, MultiLiveAnotherCutInSlot slot3, MultiLiveAnotherCutInSlot slot4)
		{
			LeaderSlotIndex = leaderSlotIndex;
			MultiLiveAnotherCutInSlot[] array = new MultiLiveAnotherCutInSlot[4] { slot1, slot2, slot3, null };
			if (slot4 != null)
			{
				array[3] = slot4;
				Slots = array;
			}
			else
			{
				array[3] = slot4;
				Slots = array;
			}
		}
	}
}
