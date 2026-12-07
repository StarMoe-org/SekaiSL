using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MusicPlay
	{
		[global::MessagePack.KeyAttribute("playStartAt")]
		public long playStartAt;

		[global::MessagePack.KeyAttribute("musicTrackType")]
		public string musicTrackType;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;
	}
}
