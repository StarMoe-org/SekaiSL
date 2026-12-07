using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiMusicRecord
	{
		[global::MessagePack.KeyAttribute("mysekaiMusicRecordId")]
		public int mysekaiMusicRecordId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;
	}
}
