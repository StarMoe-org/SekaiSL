namespace Sekai
{
	public class UseActionSetPlanData
	{
		public int AreaId { get; set; }

		public int ActionSetId { get; set; }

		public UserActionSet UserActionSet { get; set; }

		public TimeHourMinute TimeFrom { get; set; }

		public TimeHourMinute TimeTo { get; set; }

		public ActionSetData Data { get; set; }

		public int TimeFromValue
		{
			get
			{
				TimeHourMinute timeHourMinute = TimeFrom;
				int hour = timeHourMinute.Hour;
				return timeHourMinute.Minute + hour * 100;
			}
		}

		public int TimeToValue
		{
			get
			{
				TimeHourMinute timeHourMinute = TimeTo;
				int hour = timeHourMinute.Hour;
				return timeHourMinute.Minute + hour * 100;
			}
		}
	}
}
