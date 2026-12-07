using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiRank
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiRank")]
		public int mysekaiRank;

		[global::MessagePack.KeyAttribute("totalExp")]
		public int totalExp;
	}
}
