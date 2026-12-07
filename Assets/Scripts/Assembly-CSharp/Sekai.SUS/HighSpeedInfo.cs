namespace Sekai.SUS
{
	public class HighSpeedInfo
	{
		public int BarIndex { get; }

		public int TickOffset { get; }

		public float SpeedRatio { get; }

		public HighSpeedInfo(int barIndex, int tickOffset, float speedRatio)
		{
			BarIndex = barIndex;
			TickOffset = tickOffset;
			SpeedRatio = speedRatio;
		}
	}
}
