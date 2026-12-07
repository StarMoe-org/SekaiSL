using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterColorfulPass
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("receivableDays")]
		public int receivableDays;

		[global::MessagePack.KeyAttribute("presentSentence")]
		public string presentSentence;

		[global::MessagePack.KeyAttribute("expireDays")]
		public int expireDays;

		[global::MessagePack.KeyAttribute("dailyPaidGachaSpinLimit")]
		public int dailyPaidGachaSpinLimit;

		[global::MessagePack.KeyAttribute("challengeLivePointMultiple")]
		public int challengeLivePointMultiple;

		[global::MessagePack.KeyAttribute("livePointMultiple")]
		public int livePointMultiple;
	}
}
