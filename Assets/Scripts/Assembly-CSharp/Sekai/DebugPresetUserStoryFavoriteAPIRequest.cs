using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugPresetUserStoryFavoriteAPIRequest
	{
		[global::MessagePack.KeyAttribute("shareNo")]
		public int shareNo;

		[global::MessagePack.KeyAttribute("comment")]
		public string comment;

		[global::MessagePack.KeyAttribute("isSpoiler")]
		public bool isSpoiler;
	}
}
