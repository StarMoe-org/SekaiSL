using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBeginnerLoginBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("day")]
		public int day;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("loginBonusId")]
		public int loginBonusId;
	}
}
