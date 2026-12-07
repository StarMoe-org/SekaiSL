using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UpdateExpResult
	{
		[global::MessagePack.KeyAttribute("beforeTotalExp")]
		public int beforeTotalExp;

		[global::MessagePack.KeyAttribute("afterTotalExp")]
		public int afterTotalExp;

		[global::MessagePack.KeyAttribute("beforeExp")]
		public int beforeExp;

		[global::MessagePack.KeyAttribute("afterExp")]
		public int afterExp;

		[global::MessagePack.KeyAttribute("beforeLevel")]
		public int beforeLevel;

		[global::MessagePack.KeyAttribute("afterLevel")]
		public int afterLevel;
	}
}
