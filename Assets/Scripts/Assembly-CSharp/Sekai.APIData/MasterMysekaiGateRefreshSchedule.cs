using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGateRefreshSchedule
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("fromHour")]
		public int fromHour;

		[global::MessagePack.KeyAttribute("fromMinute")]
		public int fromMinute;

		[global::MessagePack.KeyAttribute("toHour")]
		public int toHour;

		[global::MessagePack.KeyAttribute("toMinute")]
		public int toMinute;
	}
}
