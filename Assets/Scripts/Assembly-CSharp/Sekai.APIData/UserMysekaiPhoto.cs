using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiPhoto
	{
		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("mysekaiPhotoDecorationId")]
		public int mysekaiPhotoDecorationId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;

		[global::MessagePack.KeyAttribute("imagePath")]
		public string imagePath;
	}
}
