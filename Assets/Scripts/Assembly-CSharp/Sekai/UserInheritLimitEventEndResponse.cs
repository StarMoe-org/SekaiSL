using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserInheritLimitEventEndResponse
	{
		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("isWorldBloomChapter")]
		public bool isWorldBloomChapter;
	}
}
