using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBeginnerLoginBonusSummary
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("loginBonusId")]
		public int loginBonusId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;
	}
}
