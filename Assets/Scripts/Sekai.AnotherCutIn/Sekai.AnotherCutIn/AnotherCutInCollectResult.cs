namespace Sekai.AnotherCutIn
{
	public sealed class AnotherCutInCollectResult
	{
		private readonly bool[] isSlotUnlock;

		public bool[] IsUnlock => isSlotUnlock;

		public bool IsUnlockCutIn(int cutInOrder)
		{
			if ((uint)cutInOrder >> 31 << 31 == 0)
			{
				bool[] array = isSlotUnlock;
				if (array.Length <= cutInOrder)
				{
					return false;
				}
				return array[cutInOrder];
			}
			return false;
		}

		public AnotherCutInCollectResult(bool[] isSlotUnlock)
		{
			this.isSlotUnlock = isSlotUnlock;
		}
	}
}
