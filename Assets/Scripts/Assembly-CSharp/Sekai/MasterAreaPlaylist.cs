using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAreaPlaylist
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("bgmName")]
		public string bgmName;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("assetbundleName2")]
		public string assetbundleName2;

		[global::MessagePack.KeyAttribute("bgmName2")]
		public string bgmName2;
	}
}
