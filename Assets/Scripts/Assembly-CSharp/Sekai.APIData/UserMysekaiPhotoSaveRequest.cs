using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiPhotoSaveRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiPhotoDecorationId")]
		public int mysekaiPhotoDecorationId;

		[global::MessagePack.KeyAttribute("photoImage")]
		public string photoImage;
	}
}
