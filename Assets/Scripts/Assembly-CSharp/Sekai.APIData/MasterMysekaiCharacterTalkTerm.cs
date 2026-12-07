using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkTerm
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;
	}
}
