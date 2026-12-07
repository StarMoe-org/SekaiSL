using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiMusicPlayFixtureSetting
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiMusicRecordId")]
		public int mysekaiMusicRecordId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("isInstrumental")]
		public bool isInstrumental;
	}
}
