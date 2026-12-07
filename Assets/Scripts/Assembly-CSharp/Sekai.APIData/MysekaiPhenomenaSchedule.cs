using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiPhenomenaSchedule
	{
		[global::MessagePack.KeyAttribute("mysekaiRefreshTimePeriodId")]
		public int mysekaiRefreshTimePeriodId;

		[global::MessagePack.KeyAttribute("scheduleDate")]
		public long scheduleDate;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaId")]
		public int mysekaiPhenomenaId;
	}
}
