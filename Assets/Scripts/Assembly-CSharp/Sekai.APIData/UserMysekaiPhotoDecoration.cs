using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiPhotoDecoration
	{
		[global::MessagePack.KeyAttribute("mysekaiPhotoDecorationId")]
		public int mysekaiPhotoDecorationId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;
	}
}
