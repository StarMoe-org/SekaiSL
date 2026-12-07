namespace Sekai
{
	public class EventBreakTimeViewData
	{
		public float BreakPointRatio { get; set; }

		public float BreakPointPercentage { get; set; }

		public float TimeUntilFullRecoveryMinutes { get; set; }

		public int DisplayCurrentPoint { get; set; }

		public bool IsOverMaxValue { get; set; }

		public EventBreakTimeViewData(float breakPointRatio, float breakPointPercentage, float timeUntilFullRecoveryMinutes, int displayCurrentPoint, bool isOverMaxValue)
		{
			BreakPointRatio = breakPointRatio;
			BreakPointPercentage = breakPointPercentage;
			TimeUntilFullRecoveryMinutes = timeUntilFullRecoveryMinutes;
			DisplayCurrentPoint = displayCurrentPoint;
			IsOverMaxValue = isOverMaxValue;
		}
	}
}
