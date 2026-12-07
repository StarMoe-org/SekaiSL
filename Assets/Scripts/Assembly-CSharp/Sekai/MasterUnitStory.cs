using System.Linq;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterUnitStory
	{
		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("chapters")]
		public MasterUnitStoryChapter[] chapters;

		public MasterUnitStoryChapter GetChapter(int chapterId)
		{
			return chapters.Where((MasterUnitStoryChapter x) => x.id == chapterId).FirstOrDefault();
		}

		public int GetUnitStoryEpisodeGroupId()
		{
			return chapters.SelectMany((MasterUnitStoryChapter chapter) => chapter.episodes).First().unitStoryEpisodeGroupId;
		}
	}
}
