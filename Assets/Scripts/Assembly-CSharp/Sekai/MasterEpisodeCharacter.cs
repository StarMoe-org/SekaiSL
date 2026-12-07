using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEpisodeCharacter
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("character2dId")]
		public int character2dId;

		[global::MessagePack.KeyAttribute("storyType")]
		public string storyType;

		[global::MessagePack.KeyAttribute("episodeId")]
		public int episodeId;

		[global::MessagePack.IgnoreMemberAttribute]
		public StoryType StoryType => global::CP.TextUtility.StringToEnum(storyType, StoryType.unit_story);
	}
}
