using System;

namespace Sekai.AnotherCutIn
{
	public class SoloLiveFormationData
	{
		public const int CUTIN_MAX_COUNT = 6;

		public readonly SoloLiveAnotherCutInCardData[] Cards;

		public readonly SoloLiveAnotherCutInSlot[] Slots;

		public SoloLiveFormationData(SoloLiveAnotherCutInCardData[] cards)
		{
			Cards = cards;
			Slots = new SoloLiveAnotherCutInSlot[6];
			SoloLiveAnotherCutInSlot[] slots2;
			long num3;
			if (cards.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					SoloLiveAnotherCutInCardData soloLiveAnotherCutInCardData = cards[(nint)num];
					int cutInSlotIndex = soloLiveAnotherCutInCardData.CutInSlotIndex;
					if ((uint)cutInSlotIndex >> 31 << 31 == 0)
					{
						SoloLiveAnotherCutInSlot[] slots = Slots;
						SoloLiveAnotherCutInSlot soloLiveAnotherCutInSlot = new SoloLiveAnotherCutInSlot(soloLiveAnotherCutInCardData.MasterRank, cardExists: true);
						object obj = soloLiveAnotherCutInSlot;
						if (((!slots.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						slots[cutInSlotIndex] = soloLiveAnotherCutInSlot;
					}
					if (num2 + 1 >= cards.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				slots2 = Slots;
				num3 = 0L;
			}
			else
			{
				slots2 = Slots;
				num3 = 0L;
			}
			while (true)
			{
				if (num3 >= slots2.Length)
				{
					return;
				}
				if (slots2[(nint)num3] == null)
				{
					SoloLiveAnotherCutInSlot soloLiveAnotherCutInSlot2 = new SoloLiveAnotherCutInSlot(0, cardExists: false);
					object obj2 = soloLiveAnotherCutInSlot2;
					if (((!slots2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						break;
					}
					slots2[(nint)num3] = soloLiveAnotherCutInSlot2;
					slots2 = Slots;
				}
				num3++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}
	}
}
