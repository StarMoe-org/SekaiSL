using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserArchiveEventEpisodeStatus 
	{
		[global::MessagePack.KeyAttribute("storyType")]
		public string storyType;

		[global::MessagePack.KeyAttribute("episodeId")]
		public int episodeId;

		[global::MessagePack.KeyAttribute("status")]
		public string status;

		[global::MessagePack.KeyAttribute("isNotSkipped")]
		public bool isNotSkipped;

		[global::MessagePack.IgnoreMemberAttribute]
		public int EpisodeId => episodeId;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsNotSkipped => isNotSkipped;

		[global::MessagePack.IgnoreMemberAttribute]
		public StoryType StoryType => global::CP.TextUtility.StringToEnum(storyType, StoryType.unit_story);

		
	}
}
