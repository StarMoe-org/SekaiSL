using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiMusicPlaySetRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiMusicRecordId")]
		public int mysekaiMusicRecordId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int? musicVocalId;

		[global::MessagePack.KeyAttribute("isInstrumental")]
		public bool isInstrumental;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("textureId")]
		public int textureId;
	}
}
