using System;
using System.Linq;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSpecialStory : IMasterStory, global::System.IEquatable<global::Sekai.IMasterStory>
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("episodes")]
		public MasterSpecialStoryEpisode[] episodes;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public string Title => string.Empty;

		[global::MessagePack.IgnoreMemberAttribute]
		public string AssetbundleName => assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public StoryType StoryType => StoryType.special_story;

		public MasterSpecialStoryEpisode GetEpisode(int episodeId)
		{
			return episodes.Where((MasterSpecialStoryEpisode x) => x.id == episodeId).FirstOrDefault();
		}

		public MasterSpecialStoryEpisode GetEpisodeByEpisodeNo(int episodeNo)
		{
			return episodes.Where((MasterSpecialStoryEpisode x) => x.episodeNo == episodeNo).FirstOrDefault();
		}

		bool global::System.IEquatable<global::Sekai.IMasterStory>.Equals(IMasterStory other)
		{
			if (other != null)
			{
				if (!(GetType() == other.GetType()))
				{
					return false;
				}
				return id == other.Id;
			}
			return false;
		}
	}
}
