using System;

namespace Sekai
{
	public class EventBreakTimeGaugeSetupConfig
	{
		public EventBreakTimeViewData ViewData { get; set; }

		public bool UseInfoButton { get; set; }

		public bool UseAnimation { get; set; } = true;

		public global::System.Func<global::Sekai.EventBreakTimeViewData> OnGaugeClickedCallback { get; set; }

		public bool ShouldShow { get; set; } = true;
	}
}
