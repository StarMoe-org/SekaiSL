using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class UserWorldBloom
	{
		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("worldBloomChapterPoint")]
		public int worldBloomChapterPoint;

		[global::MessagePack.KeyAttribute("worldBloomChapterPointUpdateAt")]
		public long worldBloomChapterPointUpdateAt;

		[global::MessagePack.KeyAttribute("rank")]
		public int rank;
	}
}
