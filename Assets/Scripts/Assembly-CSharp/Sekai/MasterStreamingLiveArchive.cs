using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterStreamingLiveArchive
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualLivePart")]
		public int virtualLivePart;

		[global::MessagePack.KeyAttribute("streamingLiveSetlists")]
		public MasterStreamingLiveSetlist[] streamingLiveSetlists;

		[global::MessagePack.KeyAttribute("playTime")]
		public string playTime;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("streamingLiveCategoryId")]
		public int streamingLiveCategoryId;
	}
}
