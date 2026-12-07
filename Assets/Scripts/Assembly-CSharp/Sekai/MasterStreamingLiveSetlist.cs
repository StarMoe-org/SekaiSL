using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterStreamingLiveSetlist
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualLivePart")]
		public int virtualLivePart;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("chapterId")]
		public int chapterId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("characterIds")]
		public int[] characterIds;

		[global::MessagePack.KeyAttribute("virtualLiveSetlistType")]
		public string virtualLiveSetlistType;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		
	}
}
