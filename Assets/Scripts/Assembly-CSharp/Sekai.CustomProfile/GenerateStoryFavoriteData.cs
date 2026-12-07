using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateStoryFavoriteData
	{
		[global::MessagePack.KeyAttribute(0)]
		public int shareNo;

		[global::MessagePack.KeyAttribute(1)]
		public string storyType;

		[global::MessagePack.KeyAttribute(2)]
		public int storyId;

		[global::MessagePack.KeyAttribute(3)]
		public string comment;

		[global::MessagePack.KeyAttribute(4)]
		public bool isSpoiler;
	}
}
