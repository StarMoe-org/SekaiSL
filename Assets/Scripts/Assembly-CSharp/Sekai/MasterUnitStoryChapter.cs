using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterUnitStoryChapter : IMasterStory, global::System.IEquatable<global::Sekai.IMasterStory>
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("chapterNo")]
		public int chapterNo;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("episodes")]
		public MasterUnitStoryEpisode[] episodes;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public string Title => title;

		[global::MessagePack.IgnoreMemberAttribute]
		public string AssetbundleName => assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public StoryType StoryType => StoryType.unit_story;

		public MasterUnitStoryEpisode GetEpisode(int episodeId)
		{
			return episodes.Where((MasterUnitStoryEpisode x) => x.id == episodeId).FirstOrDefault();
		}

		public MasterUnitStoryEpisode GetEpisodeByEpisodeNo(int episodeNo)
		{
			return episodes.Where((MasterUnitStoryEpisode x) => x.episodeNo == episodeNo).FirstOrDefault();
		}

		public int GetUnitStoryEpisodeGroupId()
		{
			return episodes.First().unitStoryEpisodeGroupId;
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
