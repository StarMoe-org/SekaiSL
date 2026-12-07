using System;

namespace Sekai.AnotherCutIn
{
	public sealed class AnotherCutInCollector
	{
		private readonly int unlockMasterRank;

		public AnotherCutInCollector(int unlockMasterRank)
		{
			this.unlockMasterRank = unlockMasterRank;
		}

		public AnotherCutInCollectResult CollectSinglePlay(SoloLiveFormationData formation)
		{
			bool[] array = new bool[formation.Slots.Length];
			SoloLiveAnotherCutInCardData[] cards = formation.Cards;
			int num = cards.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					SoloLiveAnotherCutInCardData soloLiveAnotherCutInCardData = cards[(nint)num2];
					int cutInSlotIndex = soloLiveAnotherCutInCardData.CutInSlotIndex;
					if ((uint)cutInSlotIndex >> 31 << 31 == 0)
					{
						bool isAnotherCutIn = soloLiveAnotherCutInCardData.IsAnotherCutIn;
						int masterRank = soloLiveAnotherCutInCardData.MasterRank;
						int num4 = unlockMasterRank;
						array[cutInSlotIndex] = isAnotherCutIn && num4 <= masterRank;
					}
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return new AnotherCutInCollectResult(array);
			}
			return new AnotherCutInCollectResult(array);
		}

		public MultiLiveAnotherCutInCollectResultCollection CollectMultiPlay(MultiLiveFormationData[] formations)
		{
			bool[] array = new bool[formations[0].Slots.Length];
			int num = formations.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					int leaderSlotIndex = formations[(nint)num2].LeaderSlotIndex;
					if ((uint)leaderSlotIndex >> 31 << 31 == 0)
					{
						array[leaderSlotIndex] = true;
					}
					if (num3 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			AnotherCutInCollectResult[] array2 = new AnotherCutInCollectResult[num];
			if (formations.Length >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					MultiLiveFormationData multiLiveFormationData = formations[(nint)num4];
					bool[] array3 = new bool[multiLiveFormationData.Slots.Length];
					MultiLiveAnotherCutInSlot[] slots = multiLiveFormationData.Slots;
					int num6 = 0;
					long num7 = 0L;
					int num8 = -32;
					int num9;
					while (true)
					{
						num9 = slots.Length;
						if (num6 >= num9)
						{
							break;
						}
						if ((uint)num6 >= (uint)num9)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num6 >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						MultiLiveAnotherCutInSlot multiLiveAnotherCutInSlot = slots[(nint)num7];
						bool isAnotherCutIn = multiLiveAnotherCutInSlot.IsAnotherCutIn;
						int masterRank = multiLiveAnotherCutInSlot.MasterRank;
						int num10 = unlockMasterRank;
						array3[(nint)(num8 + 32L)] = array3[(nint)(num8 + 32L)] | (isAnotherCutIn && num10 <= masterRank);
						slots = multiLiveFormationData.Slots;
						num6++;
						num7++;
						num8++;
					}
					if (num9 >= 1)
					{
						int num11 = array.Length;
						long num12 = 0L;
						int num13 = -32;
						while (true)
						{
							if ((uint)num12 >= (uint)num11)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (!array[(nint)(num13 + 32L)])
							{
								if ((uint)num12 >= (uint)array3.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array3[(nint)(num13 + 32L)] = false;
							}
							if ((uint)num9 == num12 + 1L)
							{
								break;
							}
							num12++;
							num13++;
						}
					}
					array2[(nint)num4] = new AnotherCutInCollectResult(array3);
					if (num5 + 1 >= formations.Length)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
				}
				return new MultiLiveAnotherCutInCollectResultCollection(array2);
			}
			return new MultiLiveAnotherCutInCollectResultCollection(array2);
		}

		private bool IsUnlockAnotherCutIn(MultiLiveAnotherCutInSlot slot)
		{
			bool isAnotherCutIn = slot.IsAnotherCutIn;
			int masterRank = slot.MasterRank;
			int num = unlockMasterRank;
			return isAnotherCutIn && num <= masterRank;
		}

		private bool IsUnlockAnotherCutIn(int cardMasterRank, bool isAnotherCutIn)
		{
			return unlockMasterRank <= cardMasterRank && isAnotherCutIn;
		}
	}
}
