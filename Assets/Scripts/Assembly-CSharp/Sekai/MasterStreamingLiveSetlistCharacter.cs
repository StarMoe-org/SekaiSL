using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterStreamingLiveSetlistCharacter
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("streamingLiveSetListId")]
		public int streamingLiveSetListId;

		[global::MessagePack.KeyAttribute("virtualLivePart")]
		public int virtualLivePart;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;
	}
}
