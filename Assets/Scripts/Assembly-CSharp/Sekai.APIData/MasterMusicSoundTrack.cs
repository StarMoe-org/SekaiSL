using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicSoundTrack
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		[global::MessagePack.KeyAttribute("creator")]
		public string creator;

		[global::MessagePack.KeyAttribute("musicSoundTrackCategoryId")]
		public int musicSoundTrackCategoryId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("assetbundleFileName")]
		public string assetbundleFileName;
	}
}
