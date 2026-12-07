using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiRefreshTimePeriod
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("startHour")]
		public int startHour;

		[global::MessagePack.KeyAttribute("endHour")]
		public int endHour;
	}
}
