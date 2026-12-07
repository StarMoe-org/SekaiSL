namespace Sekai.SUS
{
	public class VolumeInfo
	{
		public int BarIndex { get; }

		public int TickOffset { get; }

		public float Volume { get; }

		public VolumeInfo(int barIndex, int tickOffset, float volume)
		{
			BarIndex = barIndex;
			TickOffset = tickOffset;
			Volume = volume;
		}
	}
}
