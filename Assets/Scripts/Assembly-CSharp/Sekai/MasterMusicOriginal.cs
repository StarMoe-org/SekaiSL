using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicOriginal
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("videoLink")]
		public string videoLink;
	}
}
